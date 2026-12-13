using System;
using RotaryHeart.Lib.SerializableDictionary;

namespace RotaryHeart.Lib;

[Serializable]
public class NestedDict : SerializableDictionaryBase<int, NestedExample>
{
}
