using System.Collections.Generic;
using Azur.Core.MMap;
using Unity.Mathematics;

namespace Lens.Gameplay.Managers.Avatar;

[SOData(typeof(CustomAniIndexer), ignoreLogicCheck = true)]
public class CustomAniIndexerSOData : ISOData
{
	private struct AnimKey(int type, int groupName, int matchNum, int suffix, int aniName)
	{
		public int type = type;

		public int groupName = groupName;

		public int matchNum = matchNum;

		public int suffix = suffix;

		public int aniName = aniName;
	}

	public class SerializeInfo
	{
		public int baseAniCount;

		public int aniCount;

		public int faceAniCount;

		public NewAniItem[] allAnis;

		public int totalAniCount => baseAniCount + aniCount + faceAniCount;

		public void FromSource(CustomAniIndexer source)
		{
			int num = CountAniItems(source);
			allAnis = new NewAniItem[num];
			int aniIndex = 0;
			for (int i = 0; i < source.m_baseAniList.Count; i++)
			{
				AddAniItem(source.m_baseAniList.get_Item(i), ref aniIndex);
			}
			baseAniCount = aniIndex;
			for (int j = 0; j < source.m_aniList.Count; j++)
			{
				AddAniItem(source.m_aniList.get_Item(j), ref aniIndex);
			}
			aniCount = aniIndex - baseAniCount;
			for (int k = 0; k < source.m_faceAniList.Count; k++)
			{
				AddAniItem(source.m_faceAniList.get_Item(k), ref aniIndex);
			}
			faceAniCount = aniIndex - aniCount - baseAniCount;
		}

		public void ToBytes(IMemoryWriter writer)
		{
			int num = totalAniCount;
			writer.Write(baseAniCount);
			writer.Write(aniCount);
			writer.Write(faceAniCount);
			writer.Write(num);
			for (int i = 0; i < num; i++)
			{
				allAnis[i].ToBytes(writer);
			}
		}

		private void AddAniItem(AniItem aniItem, ref int aniIndex)
		{
			if (IsAniItemValid(aniItem))
			{
				allAnis[aniIndex++] = new NewAniItem(aniItem);
			}
		}

		private static bool IsAniItemValid(AniItem aniItem)
		{
			return aniItem != null;
		}

		private static int CountAniItems(CustomAniIndexer source)
		{
			int num = 0;
			for (int i = 0; i < source.m_baseAniList.Count; i++)
			{
				if (IsAniItemValid(source.m_baseAniList.get_Item(i)))
				{
					num++;
				}
			}
			for (int j = 0; j < source.m_aniList.Count; j++)
			{
				if (IsAniItemValid(source.m_aniList.get_Item(j)))
				{
					num++;
				}
			}
			for (int k = 0; k < source.m_faceAniList.Count; k++)
			{
				if (IsAniItemValid(source.m_faceAniList.get_Item(k)))
				{
					num++;
				}
			}
			return num;
		}
	}

	private const int Type_Base = 0;

	private const int Type_Default = 1;

	private const int Type_Face = 2;

	private static CustomAniIndexerSOData s_Instance;

	private Dictionary<int2, VString> m_AllAniDict;

	private Dictionary<AnimKey, VString> m_AllAniGroupDict;

	private SerializeInfo m_SerializeInfo;

	public static CustomAniIndexerSOData Instance
	{
		get
		{
			if (s_Instance == null)
			{
				s_Instance = SODataManager.GetSOData<CustomAniIndexerSOData>(CustomAniIndexer.assetPath);
			}
			return s_Instance;
		}
	}

	public void FromSource(object sourceObj)
	{
		CustomAniIndexer source = sourceObj as CustomAniIndexer;
		m_SerializeInfo = new SerializeInfo();
		m_SerializeInfo.FromSource(source);
		InitDict();
	}

	private void InitDict()
	{
		int totalAniCount = m_SerializeInfo.totalAniCount;
		m_AllAniDict = new Dictionary<int2, VString>(totalAniCount);
		m_AllAniGroupDict = new Dictionary<AnimKey, VString>(totalAniCount);
		int aniIndex = 0;
		AddToDict(0, m_SerializeInfo.baseAniCount, ref aniIndex);
		AddToDict(1, m_SerializeInfo.aniCount, ref aniIndex);
		AddToDict(2, m_SerializeInfo.faceAniCount, ref aniIndex);
	}

	private void AddToDict(int type, int count, ref int aniIndex)
	{
		for (int i = 0; i < count; i++)
		{
			AddAniItem(type, ref m_SerializeInfo.allAnis[aniIndex]);
			aniIndex++;
		}
	}

	private void AddAniItem(int type, ref NewAniItem aniItem)
	{
		int2 key = ToNameKey(type, aniItem.name);
		m_AllAniDict.set_Item(key, aniItem.path);
		AnimKey key2 = ToGroupKey(type, aniItem.groupName, aniItem.matchNum, aniItem.suffix, aniItem.aniName);
		m_AllAniGroupDict.set_Item(key2, aniItem.path);
	}

	private static int2 ToNameKey(int type, VString name)
	{
		return new int2(type, name.key);
	}

	private static AnimKey ToGroupKey(int type, VString groupName, VString matchNum, VString suffix, VString aniName)
	{
		return new AnimKey(type, groupName.key, matchNum.key, suffix.key, aniName.key);
	}

	public int CalculateBytesLength()
	{
		return 16 + 24 * m_SerializeInfo.allAnis.Length;
	}

	public void ToBytes(IMemoryWriter writer)
	{
		m_SerializeInfo.ToBytes(writer);
	}

	public void FromBytes(IMemoryReader reader)
	{
		int num = reader.ReadInt32();
		int num2 = reader.ReadInt32();
		int num3 = reader.ReadInt32();
		int capacity = reader.ReadInt32();
		NewAniItem aniItem = default;
		m_AllAniDict = new Dictionary<int2, VString>(capacity);
		m_AllAniGroupDict = new Dictionary<AnimKey, VString>(capacity);
		for (int i = 0; i < num; i++)
		{
			aniItem.FromBytes(reader);
			AddAniItem(0, ref aniItem);
		}
		for (int j = 0; j < num2; j++)
		{
			aniItem.FromBytes(reader);
			AddAniItem(1, ref aniItem);
		}
		for (int k = 0; k < num3; k++)
		{
			aniItem.FromBytes(reader);
			AddAniItem(2, ref aniItem);
		}
	}

	private VString GetClipPathByName(int type, VString name)
	{
		int2 key = ToNameKey(type, name);
		if (m_AllAniDict.TryGetValue(key, out var value))
		{
			return value;
		}
		return VString.Invalid;
	}

	private VString GetClipPathByGroup(int type, VString raceType, VString matchNum, VString suffix, VString aniName)
	{
		AnimKey key = ToGroupKey(type, raceType, matchNum, suffix, aniName);
		if (m_AllAniGroupDict.TryGetValue(key, out var value))
		{
			return value;
		}
		return VString.Invalid;
	}

	public VString GetBaseAniClipPath(VString fullAniName)
	{
		return GetClipPathByName(0, fullAniName);
	}

	public string GetBaseAniClipPath(string fullAniName)
	{
		return GetBaseAniClipPath(VString.SmartToVString(fullAniName)).value;
	}

	public VString GetBaseAniClipPath(VString raceType, VString matchNum, VString aniName, VString suffix)
	{
		return GetClipPathByGroup(0, raceType, matchNum, suffix, aniName);
	}

	public string GetBaseAniClipPath(string raceType, string matchNum, string aniName, string suffix = null)
	{
		return GetBaseAniClipPath(VString.SmartToVString(raceType), VString.SmartToVString(matchNum), VString.ToLowerExistedVString(aniName), VString.ToLowerExistedVString(suffix)).value;
	}

	public VString GetAniClipPath(VString fullAniName)
	{
		return GetClipPathByName(1, fullAniName);
	}

	public string GetAniClipPath(string fullAniName)
	{
		return GetAniClipPath(VString.SmartToVString(fullAniName)).value;
	}

	public VString GetAniClipPath(VString raceType, VString matchNum, VString aniName, VString suffix, bool ignoreCase = false)
	{
		return GetClipPathByGroup(1, raceType, matchNum, suffix, aniName);
	}

	public string GetAniClipPath(string raceType, string matchNum, string aniName, string suffix = null, bool ignoreCase = false)
	{
		return GetAniClipPath(VString.SmartToVString(raceType), VString.SmartToVString(matchNum), VString.ToLowerExistedVString(aniName), VString.ToLowerExistedVString(suffix)).value;
	}

	public VString GetFaceAniClipPath(VString fullAniName)
	{
		return GetClipPathByName(2, fullAniName);
	}

	public string GetFaceAniClipPath(string fullAniName)
	{
		return GetFaceAniClipPath(VString.SmartToVString(fullAniName)).value;
	}

	public VString GetFaceAniClipPath(VString raceType, VString matchNum, VString aniName)
	{
		return GetClipPathByGroup(2, raceType, matchNum, VString.Invalid, aniName);
	}

	public string GetFaceAniClipPath(string raceType, string matchNum, string aniName)
	{
		return GetFaceAniClipPath(VString.SmartToVString(raceType), VString.SmartToVString(matchNum), VString.ToLowerExistedVString(aniName)).value;
	}
}
