using RotaryHeart.Lib.SerializableDictionary;
using UnityEngine;

namespace RotaryHeart.Lib;

[CreateAssetMenu(fileName = "NestedDB.asset", menuName = "Nested DB")]
public class NestedDB : ScriptableObject
{
	[SerializeField]
	[ID("id")]
	public MainDict nested;
}
