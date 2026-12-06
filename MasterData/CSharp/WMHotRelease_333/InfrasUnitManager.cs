using System.Collections.Generic;
using UnityEngine;

public class InfrasUnitManager
{
	private static InfrasUnitManager _inst;

	public static Dictionary<int, AnimState> DicChoseAnimState = new Dictionary<int, AnimState>
	{
		{
			0,
			AnimState.b_idle
		},
		{
			1,
			AnimState.b_relax
		},
		{
			2,
			AnimState.b_walk
		}
	};

	public static InfrasUnitManager Inst => _inst ?? (_inst = new InfrasUnitManager());

	public Dictionary<int, InfrasBaseUnitCtrl> DicInfrasUnitCtrls { get; } = new Dictionary<int, InfrasBaseUnitCtrl>();

	public static InfrasBaseUnitCtrl CreateCardCorpUnit(CardBaseModel info, Transform parent, Vector3 pos, int index)
	{
		return CreateUnitByInfo(info, parent, pos, index);
	}

	public static InfrasBaseUnitCtrl CreateCardAppendCorpUnit(int cardId, int skinId, Transform parent, Vector3 pos, int index)
	{
		return CreateAppendUnitByInfo(cardId, skinId, parent, pos, index);
	}

	private static InfrasBaseUnitCtrl CreateUnitByInfo(CardBaseModel info, Transform parent, Vector3 pos, int index)
	{
		GameObject go = CreateUnitGameObject(info.SkinInfo.InfrasModelPath);
		InfrasBaseUnitCtrl infrasBaseUnitCtrl = go.RequireHotComponent<InfrasBaseUnitCtrl>();
		infrasBaseUnitCtrl.Init(parent, info, pos, index);
		Inst.AddUnitCtrl(infrasBaseUnitCtrl);
		return infrasBaseUnitCtrl;
	}

	private static InfrasBaseUnitCtrl CreateAppendUnitByInfo(int cardId, int skinId, Transform parent, Vector3 pos, int index)
	{
		SkinInfo skinInfo = SkinInfoCache.inst.Get(cardId.ToString(), skinId.ToString());
		GameObject go = CreateUnitGameObject(skinInfo.InfrasModelPath);
		InfrasBaseUnitCtrl infrasBaseUnitCtrl = go.RequireHotComponent<InfrasBaseUnitCtrl>();
		infrasBaseUnitCtrl.InitAppend(parent, cardId, skinInfo, pos, index);
		Inst.AddUnitCtrl(infrasBaseUnitCtrl);
		return infrasBaseUnitCtrl;
	}

	private static GameObject CreateUnitGameObject(string resPath)
	{
		float num = WMUtils.Tick;
		GameObject gameObject = null;
		try
		{
			gameObject = Common.CreateObj<GameObject>(resPath);
		}
		catch
		{
			gameObject = new GameObject("NLLL");
		}
		if (AppOptions.inst.showLoadTime)
		{
			Debug.LogError("模型（" + resPath + "）创建耗时：" + ((float)WMUtils.Tick - num) + " ms");
			num = WMUtils.Tick;
		}
		return gameObject;
	}

	public void AddUnitCtrl(InfrasBaseUnitCtrl unitModel)
	{
		DicInfrasUnitCtrls.Add(unitModel.cardId, unitModel);
	}

	public void RemoveUnitCtrl(int cardId)
	{
		if (DicInfrasUnitCtrls.ContainsKey(cardId))
		{
			DicInfrasUnitCtrls.get_Item(cardId).DestroySelf();
			DicInfrasUnitCtrls.Remove(cardId);
			ClientCache.GetInfrasContainer().DispatchOnHideCardTalk(cardId);
		}
	}

	public void RemoveAllUnitCtrl()
	{
		foreach (KeyValuePair<int, InfrasBaseUnitCtrl> dicInfrasUnitCtrl in DicInfrasUnitCtrls)
		{
			dicInfrasUnitCtrl.Value.DestroySelf();
			ClientCache.GetInfrasContainer().DispatchOnHideCardTalk(dicInfrasUnitCtrl.Key);
		}
		DicInfrasUnitCtrls.Clear();
	}

	public AnimState ChangeCardState(int cardId, AnimState type = AnimState.none)
	{
		InfrasBaseUnitCtrl infrasBaseUnitCtrl = DicInfrasUnitCtrls.get_Item(cardId);
		if (type == AnimState.none)
		{
			int key = Random.Range(0, 3);
			type = DicChoseAnimState.get_Item(key);
		}
		infrasBaseUnitCtrl.PlayAnim(type);
		return type;
	}
}
