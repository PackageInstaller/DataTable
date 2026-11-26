using System;
using System.Collections.Generic;
using System.IO;
using Azur.Core.MMap;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public struct NewAniItem
{
	public class SortComparer : IComparer<NewAniItem>
	{
		public int Compare(NewAniItem x, NewAniItem y)
		{
			return x.groupName.CompareTo(y.groupName);
		}
	}

	public const int Size = 24;

	public VString groupName;

	public VString name;

	public VString matchNum;

	public VString suffix;

	public VString aniName;

	public VString path;

	public bool isContainsAnim => true;

	public NewAniItem(AniItem source)
	{
		groupName = SODataHelper.ToVString_EmptyIsNull(source.groupName);
		name = SODataHelper.ToVString_EmptyIsNull(source.name);
		matchNum = SODataHelper.ToVString_EmptyIsNull(source.matchNum);
		suffix = SODataHelper.ToVString_EmptyIsNull(source.suffix);
		aniName = SODataHelper.ToVString_EmptyIsNull(source.aniName.ToLower());
		path = SODataHelper.AssetPathToVString(source.path);
	}

	public bool Check()
	{
		if (groupName.isValid && name.isValid && matchNum.isValid && aniName.isValid && path.isValid)
		{
			return File.Exists(Path.GetFullPath(path.value));
		}
		return false;
	}

	public void ToBytes(IMemoryWriter writer)
	{
		writer.Write(groupName.key);
		writer.Write(name.key);
		writer.Write(matchNum.key);
		writer.Write(suffix.key);
		writer.Write(aniName.key);
		writer.Write(path.key);
	}

	public void FromBytes(IMemoryReader reader)
	{
		groupName = reader.ReadVString();
		name = reader.ReadVString();
		matchNum = reader.ReadVString();
		suffix = reader.ReadVString();
		aniName = reader.ReadVString();
		path = reader.ReadVString();
	}
}
