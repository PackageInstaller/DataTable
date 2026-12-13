using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SoulMergeSuHunPanelData
{
	public long m_resultInstanceID;

	public int SoulTemplateId;

	public List<int> m_quickInputPropIds;

	public List<long> MaterialList;

	public List<int> MarkPropList;

	public Dictionary<int, int> PropDic;

	public bool IsSlimMode;

	private List<long> m_labelMaterialIdList;

	private List<int> m_lockPropIdList;

	private List<ItemInfo> m_useMaterialList;

	public SoulMergeSuHunPanelData()
	{
		Init();
	}

	public void Init()
	{
		m_resultInstanceID = -1L;
		SoulTemplateId = 0;
		if (MaterialList == null)
		{
			MaterialList = new List<long>();
		}
		MaterialList.Clear();
		if (m_quickInputPropIds == null)
		{
			m_quickInputPropIds = new List<int>();
		}
		m_quickInputPropIds.Clear();
		if (MarkPropList == null)
		{
			MarkPropList = new List<int>();
		}
		MarkPropList.Clear();
		if (m_lockPropIdList == null)
		{
			m_lockPropIdList = new List<int>();
		}
		m_lockPropIdList.Clear();
		if (PropDic == null)
		{
			PropDic = new Dictionary<int, int>();
		}
		PropDic.Clear();
	}

	public SoulMergeSuHunPanelData CopyData()
	{
		SoulMergeSuHunPanelData soulMergeSuHunPanelData = new SoulMergeSuHunPanelData();
		soulMergeSuHunPanelData.SoulTemplateId = SoulTemplateId;
		soulMergeSuHunPanelData.IsSlimMode = IsSlimMode;
		if (m_quickInputPropIds != null)
		{
			soulMergeSuHunPanelData.m_quickInputPropIds.AddRange(m_quickInputPropIds);
		}
		if (MaterialList != null)
		{
			soulMergeSuHunPanelData.MaterialList = new List<long>(MaterialList.Count);
			soulMergeSuHunPanelData.MaterialList.AddRange(MaterialList);
		}
		if (MarkPropList != null && MaterialList != null && MaterialList.Count > 0)
		{
			soulMergeSuHunPanelData.MarkPropList = new List<int>(MarkPropList.Count);
			soulMergeSuHunPanelData.MarkPropList.AddRange(MarkPropList);
		}
		if (PropDic != null)
		{
			soulMergeSuHunPanelData.PropDic = new Dictionary<int, int>(PropDic.Count);
			foreach (KeyValuePair<int, int> item in PropDic)
			{
				soulMergeSuHunPanelData.PropDic.set_Item(item.Key, item.Value);
			}
		}
		return soulMergeSuHunPanelData;
	}

	public void QuickInputMaterialAndProp(List<SoulItemInfo> _1, List<PropertiesId> _1)
	{
		MaterialList.Clear();
		int num = _1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			AddMaterial(_1.get_Item(i).InstanceId, _1: false);
		}
		MarkPropList.Clear();
		m_lockPropIdList.Clear();
		UpdateMaterialProp();
		int num2 = ((_1 != null && num > 0) ? _1.Count : 0);
		for (int j = 0; j < num2; j++)
		{
			AddMarkProp(_1.get_Item(j));
			AddLockProp(_1.get_Item(j));
		}
	}

	public void ChangMode(bool _1)
	{
		IsSlimMode = _1;
		m_lockPropIdList.Clear();
	}

	public bool UpdateMaterial()
	{
		bool flag = false;
		for (int num = MaterialList.Count - 1; num >= 0; num--)
		{
			if (!IsInItemBag(MaterialList.get_Item(num)))
			{
				flag |= DelMaterial(MaterialList.get_Item(num), _1: false);
			}
		}
		if (flag)
		{
			UpdateMaterialProp();
		}
		return flag;
	}

	public bool AddMaterial(long _1, bool _1 = true)
	{
		if (MaterialList.Contains(_1))
		{
			return false;
		}
		if (IsMaterialFull())
		{
			return false;
		}
		if (!IsInItemBag(_1))
		{
			return false;
		}
		MaterialList.Add(_1);
		if (_1)
		{
			UpdateMaterialProp();
		}
		return true;
	}

	public bool DelMaterial(long _1, bool _1 = true)
	{
		if (!MaterialList.Contains(_1))
		{
			return false;
		}
		MaterialList.Remove(_1);
		if (MaterialList.Count == 0)
		{
			Init();
		}
		if (_1)
		{
			UpdateMaterialProp();
		}
		return true;
	}

	public bool IsMaterialFull()
	{
		if (MaterialList != null)
		{
			return MaterialList.Count >= ConfigDataSoulSuhunConstInfo.GetConstInfo().MaxConsumeCount;
		}
		return false;
	}

	public bool IsPropLockFull()
	{
		if (m_lockPropIdList != null)
		{
			return m_lockPropIdList.Count >= GetMaxLockCount();
		}
		return false;
	}

	public bool AddLockProp(PropertiesId _1)
	{
		if (!CanPropLock(_1) || IsPropLock(_1) || IsPropLockFull())
		{
			return false;
		}
		m_lockPropIdList.Add((int)_1);
		AddMarkProp(_1);
		return true;
	}

	public bool DelLockProp(PropertiesId _1)
	{
		if (!IsPropLock(_1))
		{
			return false;
		}
		m_lockPropIdList.Remove((int)_1);
		MarkPropList.Remove((int)_1);
		return true;
	}

	public int MaterialCount()
	{
		if (MaterialList == null)
		{
			return 0;
		}
		return MaterialList.Count;
	}

	public bool HaveMaterial(long _1)
	{
		return MaterialList.Contains(_1);
	}

	public List<int> LockPropList()
	{
		return m_lockPropIdList;
	}

	public List<int> StillCanLockPropList()
	{
		List<int> list = null;
		if (PropDic == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, int> item in PropDic)
		{
			if (!IsPropLock((PropertiesId)item.Key) && CanPropLock((PropertiesId)item.Key) && !IsPropLockFull())
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.Key);
			}
		}
		return list;
	}

	public bool IsPropMark(PropertiesId _1)
	{
		return MarkPropList.Contains((int)_1);
	}

	public bool IsPropLock(PropertiesId _1)
	{
		return m_lockPropIdList.Contains((int)_1);
	}

	public bool CanPropLock(PropertiesId _1)
	{
		if (!PropDic.ContainsKey((int)_1))
		{
			return false;
		}
		int canLockPropCount = GetCanLockPropCount();
		return PropDic.get_Item((int)_1) >= canLockPropCount;
	}

	public int GetPropNum(PropertiesId _1)
	{
		if (PropDic.ContainsKey((int)_1))
		{
			return PropDic.get_Item((int)_1);
		}
		return 0;
	}

	public int GetCanLockPropCount()
	{
		ConfigDataSoulSuhunConstInfo constInfo = ConfigDataSoulSuhunConstInfo.GetConstInfo();
		if (!IsSlimMode)
		{
			return constInfo.CanLockPropertyCount;
		}
		return constInfo.CanLockPropertyCountInSlimMode;
	}

	public int GetMaxLockCount()
	{
		ConfigDataSoulSuhunConstInfo constInfo = ConfigDataSoulSuhunConstInfo.GetConstInfo();
		if (!IsSlimMode)
		{
			return constInfo.MaxLockCount;
		}
		return constInfo.MaxLockCountInSlimMode;
	}

	public int GetMinLockCount()
	{
		ConfigDataSoulSuhunConstInfo constInfo = ConfigDataSoulSuhunConstInfo.GetConstInfo();
		if (!IsSlimMode)
		{
			return 1;
		}
		return constInfo.MinLockCountInSlimMode;
	}

	public int GetPropNum(int _1)
	{
		if (!Enum.IsDefined(typeof(PropertiesId), _1))
		{
			return 0;
		}
		return GetPropNum((PropertiesId)_1);
	}

	public List<long> GetSuhunLabelInsIdList()
	{
		if (m_labelMaterialIdList == null)
		{
			m_labelMaterialIdList = new List<long>();
		}
		m_labelMaterialIdList.Clear();
		for (int i = 0; i < MaterialList.Count; i++)
		{
			long num = MaterialList.get_Item(i);
			SoulItemInfo soulItemInfo = GameStaticVar.gamePlayer._0024JhD<SoulItemInfo>(num);
			if (soulItemInfo != null && soulItemInfo.Label == 6)
			{
				m_labelMaterialIdList.Add(num);
			}
		}
		return m_labelMaterialIdList;
	}

	public void SetUseMaterialList(List<ItemInfo> _1)
	{
		m_useMaterialList = _1;
	}

	public string GetUseMaterialStr()
	{
		int num = ((m_useMaterialList != null) ? m_useMaterialList.Count : 0);
		StringBuilder stringBuilder = ((num > 0) ? new StringBuilder() : null);
		for (int i = 0; i < num; i++)
		{
			ItemInfo itemInfo = m_useMaterialList.get_Item(i);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			stringBuilder.Append(string.Format(StringTableId.StringTableId_DuanHunConfirm5.GetString(), itemInfo.Count, configDataItemInfo.ItemName));
			if (i < num - 1)
			{
				stringBuilder.Append("、");
			}
		}
		if (stringBuilder == null)
		{
			return string.Empty;
		}
		return stringBuilder.ToString();
	}

	private void AddMarkProp(PropertiesId _1)
	{
		if (!IsPropMark(_1))
		{
			MarkPropList.Add((int)_1);
		}
	}

	private void UpdateMaterialProp()
	{
		PropDic.Clear();
		for (int i = 0; i < MaterialList.Count; i++)
		{
			SoulItemInfo soulItemInfo = GameStaticVar.gamePlayer._0024JhD<SoulItemInfo>(MaterialList.get_Item(i));
			if (soulItemInfo == null)
			{
				continue;
			}
			foreach (CommonPropertyInfo advanceProperty in soulItemInfo.AdvanceProperties)
			{
				if (PropDic.ContainsKey((int)advanceProperty.Id))
				{
					PropDic.get_Item((int)advanceProperty.Id)++;
				}
				else
				{
					PropDic.set_Item((int)advanceProperty.Id, 1);
				}
			}
			if (SoulTemplateId != 0 && SoulTemplateId != soulItemInfo.Config.BaseTemplateId)
			{
				Debug.LogError("ERROR: suhun prop template id not same:" + SoulTemplateId + " " + soulItemInfo.Config.BaseTemplateId);
			}
			SoulTemplateId = soulItemInfo.Config.BaseTemplateId;
		}
		DelInvalidLockProp();
	}

	private void DelInvalidLockProp()
	{
		for (int num = m_lockPropIdList.Count - 1; num >= 0; num--)
		{
			PropertiesId propertiesId = (PropertiesId)m_lockPropIdList.get_Item(num);
			if (!CanPropLock(propertiesId))
			{
				m_lockPropIdList.RemoveAt(num);
			}
		}
	}

	private bool IsInItemBag(long _1)
	{
		bool flag = GameStaticVar.gamePlayer._0024JhD<SoulItemInfo>(_1) != null;
		if (!flag)
		{
			Debug.LogError("ERROR: suhun prop material not in itembag:" + _1);
		}
		return flag;
	}
}
