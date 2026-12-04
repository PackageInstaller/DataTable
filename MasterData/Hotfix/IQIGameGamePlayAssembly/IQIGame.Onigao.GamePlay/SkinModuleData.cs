using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SkinModuleData
{
	public Dictionary<int, SkinData> skins { get; private set; }

	public Dictionary<int, List<SkinData>> heroSkinMap { get; private set; }

	public Dictionary<int, List<SkinData>> soulSkinMap { get; private set; }

	public List<int> accessories { get; private set; }

	public SkinModuleData(List<int> kanbanList, List<SkinPOD> skins, List<int> unlockAccessories)
	{
		GameDataCenter.PlayerData.kanbanList = kanbanList;
		if (GameDataCenter.PlayerData.kanbanList.Count == 0)
		{
			GameDataCenter.PlayerData.kanbanList.Add(APIUIPlayerProfileSetting.Default_kanban);
		}
		this.skins = new Dictionary<int, SkinData>();
		heroSkinMap = new Dictionary<int, List<SkinData>>();
		soulSkinMap = new Dictionary<int, List<SkinData>>();
		accessories = new List<int>();
		if (skins != null)
		{
			foreach (SkinPOD skin in skins)
			{
				AddSkin(skin);
			}
		}
		accessories.AddRange(unlockAccessories);
	}

	public SkinData UpdateSKin(SkinPOD pod, int type)
	{
		if (type == 3)
		{
			RemoveSkin(pod);
			return null;
		}
		if (skins.TryGetValue(pod.cid, out var value))
		{
			value.Update(pod);
			return value;
		}
		return AddSkin(pod);
	}

	private SkinData AddSkin(SkinPOD pod)
	{
		SkinData skinData = ClassPool<SkinData>.Get();
		skinData.Update(pod);
		skins.Add(skinData.cid, skinData);
		CfgSkin cfgSkin = TableCenter.skin.Get(skinData.cid);
		if (!heroSkinMap.TryGetValue(cfgSkin.HeroId, out var value))
		{
			value = new List<SkinData>();
			heroSkinMap.Add(cfgSkin.HeroId, value);
		}
		value.Add(skinData);
		if (!soulSkinMap.TryGetValue(cfgSkin.SoulId, out var value2))
		{
			value2 = new List<SkinData>();
			soulSkinMap.Add(cfgSkin.SoulId, value2);
		}
		value2.Add(skinData);
		return skinData;
	}

	private void RemoveSkin(SkinPOD pod)
	{
		CfgSkin cfgSkin = TableCenter.skin.Get(pod.cid);
		if (heroSkinMap.TryGetValue(cfgSkin.HeroId, out var value))
		{
			value.RemoveAll((SkinData x) => x.cid == pod.cid);
		}
		if (soulSkinMap.TryGetValue(cfgSkin.SoulId, out var value2))
		{
			value2.RemoveAll((SkinData x) => x.cid == pod.cid);
		}
		skins.Remove(pod.cid);
	}

	public void AddAccessory(int accessoryCid)
	{
		if (!accessories.Contains(accessoryCid))
		{
			accessories.Add(accessoryCid);
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, List<SkinData>> item in heroSkinMap)
		{
			item.Value.Clear();
		}
		heroSkinMap.Clear();
		foreach (KeyValuePair<int, List<SkinData>> item2 in soulSkinMap)
		{
			item2.Value.Clear();
		}
		soulSkinMap.Clear();
		foreach (KeyValuePair<int, SkinData> skin in skins)
		{
			ClassPool<SkinData>.Put(skin.Value);
		}
		skins.Clear();
		accessories.Clear();
	}
}
