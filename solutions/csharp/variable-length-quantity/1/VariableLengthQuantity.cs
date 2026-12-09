using System;
using System.Collections.Generic;

public static class VariableLengthQuantity
{
    private const uint SevenBitsMask = 0x7Fu;
    private const uint ContinuationBit = 0x80u;

    public static uint[] Encode(uint[] numbers)
    {
        var result = new List<uint>();

        foreach (uint number in numbers)
        {
            result.AddRange(EncodeSingle(number));
        }

        return result.ToArray();
    }

    private static IEnumerable<uint> EncodeSingle(uint number)
    {
        if (number == 0)
        {
            return new uint[] { 0 };
        }

        var bytes = new List<uint>();
        uint current = number;

        bytes.Add(current & SevenBitsMask);
        current >>= 7;

        while (current > 0)
        {
            bytes.Add((current & SevenBitsMask) | ContinuationBit);
            current >>= 7;
        }

        bytes.Reverse();
        return bytes;
    }

    public static uint[] Decode(uint[] bytes)
    {
        var result = new List<uint>();
        uint currentNumber = 0;
        bool isIncomplete = false;

        foreach (uint b in bytes)
        {
            if ((currentNumber & 0xFE000000u) != 0)
            {
                throw new InvalidOperationException();
            }

            currentNumber = (currentNumber << 7) | (b & SevenBitsMask);

            if ((b & ContinuationBit) == 0)
            {
                result.Add(currentNumber);
                currentNumber = 0;
                isIncomplete = false;
            }
            else
            {
                isIncomplete = true;
            }
        }

        if (isIncomplete)
        {
            throw new InvalidOperationException();
        }

        return result.ToArray();
    }
}
