using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DynamicDnaAsset : ScriptableObject, INameProvider
{
	public int dnaTypeHash;

	[SerializeField]
	protected string lastKnownAssetPath = "";

	[SerializeField]
	protected string lastKnownDuplicateAssetPath = "";

	[SerializeField]
	protected int lastKnownInstanceID;

	public string[] Names = new string[0];

	public string GetAssetName()
	{
		return name;
	}

	public int GetNameHash()
	{
		return 0;
	}

	public DynamicDnaAsset()
	{
		dnaTypeHash = GenerateUniqueDnaTypeHash();
	}

	public static int GenerateUniqueDnaTypeHash()
	{
		return new System.Random().Next();
	}
}
