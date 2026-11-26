using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerWardrobeData : IStoreData<WardrobeInfo>
{
	public int sex;

	public int height;

	public int complexion;

	public int presetId;

	public string headImgUrl = string.Empty;

	public string halfBodyUrl = string.Empty;

	public string battleHeadUrl = string.Empty;

	public string halfsHeadUrl = string.Empty;

	public string circleHeadUrl = string.Empty;

	public string paintUrl = string.Empty;

	public string bodyUrl = string.Empty;

	public string presetUrl = string.Empty;

	private Dictionary<int, PlayerModPartData> m_PartInfoDict = new Dictionary<int, PlayerModPartData>();

	private List<PartInfo> m_listDecorate = new List<PartInfo>();

	private Dictionary<int, Dictionary<int, int>> m_mapSex2ClothId2PresetId = new Dictionary<int, Dictionary<int, int>>();

	private List<int> m_PartIdList = new List<int>();

	public WardrobeInfo m_wardrobeInfo;

	public IReadOnlyDictionary<int, PlayerModPartData> PartInfoDict => m_PartInfoDict;

	public IReadOnlyList<PartInfo> list_Clothes => m_listDecorate;

	public IReadOnlyDictionary<int, Dictionary<int, int>> MapClothId2PresetId => m_mapSex2ClothId2PresetId;

	public IReadOnlyList<int> PartIdList => m_PartIdList;

	public PlayerModPartData GetPartInfo(int partType)
	{
		if (m_PartInfoDict.ContainsKey(partType))
		{
			return m_PartInfoDict.get_Item(partType);
		}
		return null;
	}

	public WardrobeInfo GetWardrobeInfo()
	{
		m_wardrobeInfo.parts.Clear();
		foreach (KeyValuePair<int, PlayerModPartData> item in m_PartInfoDict)
		{
			PartInfo partInfo = ProtoFactory.Get<PartInfo>();
			partInfo.type = (uint)item.Key;
			partInfo.id = (uint)item.Value.id;
			partInfo.colorFormularIds = item.Value.GetColorFormulaIds().ToArray();
			item.Value.WriteColorsToPartInfo(partInfo);
			m_wardrobeInfo.parts.Add(partInfo);
		}
		return m_wardrobeInfo;
	}

	public IReadOnlyList<int> GetPartTypeList()
	{
		return m_PartIdList;
	}

	public void Populate(WardrobeInfo basicInfo)
	{
		if (basicInfo == null)
		{
			return;
		}
		m_wardrobeInfo = basicInfo;
		if (basicInfo.ShouldSerializeSex() && basicInfo.sex != 0)
		{
			sex = (int)basicInfo.sex;
		}
		if (basicInfo.ShouldSerializeHeight() && basicInfo.height != 0)
		{
			height = (int)basicInfo.height;
		}
		if (basicInfo.ShouldSerializeComplexion() && basicInfo.complexion != 0)
		{
			complexion = (int)basicInfo.complexion;
		}
		presetId = (int)basicInfo.present;
		for (int i = 0; i < basicInfo.avatars.Count; i++)
		{
			AvatarPair avatarPair = basicInfo.avatars.get_Item(i);
			switch (basicInfo.avatars.get_Item(i).avatarType)
			{
			case "head1":
				headImgUrl = avatarPair.avatarUrl;
				break;
			case "head2":
				halfBodyUrl = avatarPair.avatarUrl;
				break;
			case "head3":
				battleHeadUrl = avatarPair.avatarUrl;
				break;
			case "head4":
				halfsHeadUrl = avatarPair.avatarUrl;
				break;
			case "head5":
				circleHeadUrl = avatarPair.avatarUrl;
				break;
			case "head6":
				paintUrl = avatarPair.avatarUrl;
				break;
			case "presetHead":
				presetUrl = avatarPair.avatarUrl;
				break;
			case "head7":
				bodyUrl = avatarPair.avatarUrl;
				break;
			}
		}
		if (basicInfo.parts == null || basicInfo.parts.Count <= 0)
		{
			return;
		}
		for (int j = 0; j < basicInfo.parts.Count; j++)
		{
			PartInfo partInfo = basicInfo.parts.get_Item(j);
			if (partInfo.ShouldSerializeType() && partInfo.type != 0)
			{
				int type = (int)partInfo.type;
				if (!m_PartInfoDict.ContainsKey(type))
				{
					PlayerModPartData value = new PlayerModPartData(partInfo);
					m_PartInfoDict.set_Item(type, value);
				}
				else
				{
					m_PartInfoDict.get_Item(type).RefreshPartData(partInfo);
				}
				if (!m_PartIdList.Contains(type))
				{
					m_PartIdList.Add(type);
				}
			}
		}
	}

	public void PopulateDecorate(ClothesInfo clothesInfo)
	{
		if (clothesInfo == null)
		{
			return;
		}
		m_listDecorate.Clear();
		int key = 0;
		if (clothesInfo != null && clothesInfo.parts != null && clothesInfo.parts.Count > 0)
		{
			for (int i = 0; i < clothesInfo.parts.Count; i++)
			{
				m_listDecorate.Add(clothesInfo.parts.get_Item(i));
				if (clothesInfo.parts.get_Item(i) != null && clothesInfo.parts.get_Item(i).type == 1)
				{
					key = (int)clothesInfo.parts.get_Item(i).id;
				}
			}
		}
		m_mapSex2ClothId2PresetId.Clear();
		if (clothesInfo.present != 0)
		{
			m_mapSex2ClothId2PresetId.set_Item((int)clothesInfo.sex, new Dictionary<int, int>());
			m_mapSex2ClothId2PresetId.get_Item((int)clothesInfo.sex).set_Item(key, (int)clothesInfo.present);
		}
	}

	public void GetAvatarData(ref AvatarData avatarData)
	{
		if (avatarData == null)
		{
			avatarData = new AvatarData();
		}
		avatarData.Refresh(this);
	}

	public void Clear()
	{
		sex = 0;
		height = 0;
		complexion = 0;
		headImgUrl = string.Empty;
		halfBodyUrl = string.Empty;
		battleHeadUrl = string.Empty;
		halfsHeadUrl = string.Empty;
		circleHeadUrl = string.Empty;
		paintUrl = string.Empty;
		bodyUrl = string.Empty;
		m_PartInfoDict.Clear();
		m_PartIdList.Clear();
	}
}
