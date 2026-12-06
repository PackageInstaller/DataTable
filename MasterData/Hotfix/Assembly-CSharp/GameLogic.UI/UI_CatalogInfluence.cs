using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CatalogInfluence : UIBase
{
	private static readonly int NODE_START_X = -319;

	private static readonly int NODE_START_Y = 673;

	private static readonly int NODE_OFFSET_X = 319;

	private static readonly int NODE_OFFSET_Y = -374;

	private static readonly int BG_START_Y = 651;

	private static readonly int LINE_START_Y = 464;

	public UINode_influence uiNode_inst;

	public UI2DSprite uiSprite_instBg;

	public UI2DSprite uiSprite_instLine;

	public Transform uiTran_add;

	private List<UINode_influence> _listInfluence = new List<UINode_influence>();

	private List<UI2DSprite> _listBg = new List<UI2DSprite>();

	private List<UI2DSprite> _listLine = new List<UI2DSprite>();

	private Ctrl_CatalogWorld _ctrl;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogInfluence_RefreshList>(CallBack_RefreshInfluence);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CatalogWorld>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestInfluence();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogInfluence_RefreshList>(CallBack_RefreshInfluence);
		ClearComponent();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogWorld_Influence", PrefabName);
	}

	private void CallBack_RefreshInfluence(List<GameData_CatalogInfluence> listInfluence)
	{
		ClearComponent();
		UpdateUI(listInfluence);
		PlayAnim();
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listInfluence.Count; i++)
		{
			Object.Destroy(_listInfluence.get_Item(i).gameObject);
		}
		for (int j = 0; j < _listBg.Count; j++)
		{
			Object.Destroy(_listBg.get_Item(j).gameObject);
		}
		for (int k = 0; k < _listLine.Count; k++)
		{
			Object.Destroy(_listLine.get_Item(k).gameObject);
		}
		_listInfluence.Clear();
		_listBg.Clear();
		_listLine.Clear();
	}

	private void UpdateUI(List<GameData_CatalogInfluence> listInfluence)
	{
		if (listInfluence == null)
		{
			return;
		}
		for (int i = 0; i < listInfluence.Count; i++)
		{
			CreateComponent(listInfluence.get_Item(i), i + 1);
			if (i % 3 == 0)
			{
				CreateBg();
			}
			if (i > 0 && i % 3 == 0)
			{
				CreateLine();
			}
		}
		Reposition();
	}

	private void CreateComponent(GameData_CatalogInfluence historyData, int index)
	{
		if (historyData != null)
		{
			UINode_influence uINode_influence = Object.Instantiate(uiNode_inst, uiTran_add);
			uINode_influence.RefreshData(historyData, index);
			GLMisc.SetActive(uINode_influence.gameObject, in_enable: true);
			uINode_influence.PlayHide();
			_listInfluence.Add(uINode_influence);
		}
	}

	private void CreateBg()
	{
		UI2DSprite uI2DSprite = Object.Instantiate(uiSprite_instBg, uiTran_add);
		GLMisc.SetActive(uI2DSprite.gameObject, in_enable: true);
		_listBg.Add(uI2DSprite);
	}

	private void CreateLine()
	{
		UI2DSprite uI2DSprite = Object.Instantiate(uiSprite_instLine, uiTran_add);
		GLMisc.SetActive(uI2DSprite.gameObject, in_enable: true);
		_listLine.Add(uI2DSprite);
	}

	private void Reposition()
	{
		if (_listInfluence != null)
		{
			for (int i = 0; i < _listInfluence.Count; i++)
			{
				Vector3 localPosition = _listInfluence.get_Item(i).gameObject.transform.localPosition;
				localPosition.x = i % 3 * NODE_OFFSET_X + NODE_START_X;
				localPosition.y = i / 3 * NODE_OFFSET_Y + NODE_START_Y;
				_listInfluence.get_Item(i).gameObject.transform.localPosition = localPosition;
			}
		}
		if (_listBg != null)
		{
			for (int j = 0; j < _listBg.Count; j++)
			{
				Vector3 localPosition2 = _listBg.get_Item(j).gameObject.transform.localPosition;
				localPosition2.x = 0f;
				localPosition2.y = j * NODE_OFFSET_Y + BG_START_Y;
				_listBg.get_Item(j).gameObject.transform.localPosition = localPosition2;
			}
		}
		if (_listLine != null)
		{
			for (int k = 0; k < _listLine.Count; k++)
			{
				Vector3 localPosition3 = _listLine.get_Item(k).gameObject.transform.localPosition;
				localPosition3.x = 0f;
				localPosition3.y = k * NODE_OFFSET_Y + LINE_START_Y;
				_listLine.get_Item(k).gameObject.transform.localPosition = localPosition3;
			}
		}
	}

	private void PlayAnim()
	{
		for (int i = 0; i < _listInfluence.Count; i++)
		{
			int idx = i;
			DelayInvoke((float)idx * 0.05f + 0.1f, () =>
			{
				if (_listInfluence.get_Item(idx) != null)
				{
					_listInfluence.get_Item(idx).PlayShow();
				}
			});
		}
	}
}
