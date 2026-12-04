using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class AssetShow_ChatBubble : AUIItemView
{
	private MonoAssetShow_ChatBubble _monoData;

	private LobbyUserDecorationInfo _userDecorationInfo;

	public void SetData(int id)
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoAssetShow_ChatBubble>();
		}
		RefreshHead();
		RefreshBubble(id);
	}

	public void ClearData()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_userDecorationInfo);
		_userDecorationInfo = default;
	}

	private void RefreshHead()
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		UserHeadItemView component = _monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		if (component != null)
		{
			component.Refresh(model.UserData.head.headId, model.UserData.head.frameId, model.UserData.Level);
		}
		_monoData.txtUsername.SetText(model.RoleName);
	}

	private void RefreshBubble(int tbId)
	{
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(tbId);
		if (decorationConfig == null)
		{
			return;
		}
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_userDecorationInfo);
		if (string.IsNullOrEmpty(decorationConfig.Prefab))
		{
			return;
		}
		_userDecorationInfo = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(decorationConfig.Id, _monoData.transBubble, Vector3.zero, Vector3.zero, Vector3.one);
		if (_userDecorationInfo.gObj != null)
		{
			UserBubbleItemView component = _userDecorationInfo.gObj.GetComponent<UserBubbleItemView>();
			if (component != null)
			{
				component.SetText(582uL);
				component.CalcuRect(float.PositiveInfinity);
			}
		}
	}
}
