using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SoulDissolveUITask(string p1) : UITask(typeof(SoulDissolveUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulDissolveUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/DissolveTipUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulDissolveUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulDissolveUIController"),
			m_ctrlName = "SoulDissolveUIController"
		}
	};

	public SoulDissolveUIController m_mainCtrl;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulDissolveUITask StartTask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(SoulDissolveUITask).Name);
		if (!(UIManager.Instance.StartUITask(p2, p2: true) is SoulDissolveUITask result))
		{
			Debug.LogError("start SoulDissolveUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterEvent();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterEvent();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	public void RegisterEvent()
	{
	}

	public void UnRegisterEvent()
	{
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulDissolveUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_btnBack", OnClose);
				m_mainCtrl.SetButtonClickListener("m_btnDissolve", OnConfirm);
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom)
		{
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				PlayUIProcess(m_mainCtrl.CreateShowUIProcess());
			}
			m_mainCtrl.UpdateView();
		}
	}

	public void OnClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateCloseUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void OnConfirm(UIControllerBase p1)
	{
		List<Rarity> setflag = new List<Rarity>();
		int num = 0;
		if (m_mainCtrl.toggleR.m_bChecked)
		{
			setflag.Add(Rarity.Rarity_R);
			num |= 1;
		}
		if (m_mainCtrl.toggleSR.m_bChecked)
		{
			setflag.Add(Rarity.Rarity_SR);
			num |= 2;
		}
		bool includediscard = m_mainCtrl.toggleDiscard.m_bChecked;
		if (includediscard)
		{
			num |= 4;
		}
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		obj.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_SoulDecompose, 0);
		obj.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_SoulDecompose, 0, num);
		if (setflag.Count == 0 && !includediscard)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DissolveSoulTip1);
			return;
		}
		new List<BagItem>();
		if (!m_playerContext.GamePlayer.CanSoulDecompose(setflag, includediscard, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return;
		}
		List<SoulItemInfo> canDecomposeSouls = m_playerContext.GamePlayer.GetCanDecomposeSouls(setflag, includediscard);
		List<BagItem> p3 = m_playerContext.GamePlayer.CalcSoulDecomposeOutput(setflag, includediscard);
		int num2 = 0;
		p3 = BagItemHelper._0024vmB(p3);
		if (p3.Count > 0)
		{
			num2 = p3.get_Item(0).m_count;
		}
		int num3 = 0;
		int num4 = 0;
		SoulItemInfo soulItemInfo = null;
		int num5 = 1;
		foreach (SoulItemInfo item in canDecomposeSouls)
		{
			Rarity rarity = item.ItemConfig.Rarity;
			if (ConfigDataSoulRarityInfo.Rarity2Info.ContainsKey(rarity))
			{
				ConfigDataSoulRarityInfo.Rarity2Info.get_Item(rarity);
				if (rarity == Rarity.Rarity_SSR)
				{
					num3++;
				}
				if (item.Level > 1)
				{
					num4++;
				}
				if (item.Level > num5)
				{
					soulItemInfo = item;
					num5 = item.Level;
				}
			}
		}
		string text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_DissolveSoulTip2), canDecomposeSouls.Count, num2);
		if (num3 > 0)
		{
			text += "\n\r";
			text += string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_DissolveSoulTip3), num3);
		}
		if (soulItemInfo != null)
		{
			text += "\n\r";
			text += string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_DissolveSoulTip4), num4, soulItemInfo.Level, ConfigDataUtils._0024Shb(soulItemInfo.ItemConfig.ItemNameStrKey));
		}
		MessageBox.Show(text, () =>
		{
			SoulDissolveReq(setflag, includediscard);
		}, () =>
		{
		});
	}

	private void SoulDissolveReq(List<Rarity> p1, bool p2)
	{
		SoulStoneDissolveNetTask soulStoneDissolveNetTask = new SoulStoneDissolveNetTask(p1, p2);
		soulStoneDissolveNetTask.EventOnStop += (Task task) =>
		{
			if (task is SoulStoneDissolveNetTask { IsNetworkError: false } soulStoneDissolveNetTask2)
			{
				if (soulStoneDissolveNetTask2.Result == 0)
				{
					if (soulStoneDissolveNetTask2.m_rwd.Count > 0)
					{
						ShowRewardUITask.StartUITask(BagItemHelper._0024vmB(soulStoneDissolveNetTask2.m_rwd));
					}
					OnClose(null);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(soulStoneDissolveNetTask2.Result);
				}
				Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
			}
			else
			{
				Debug.LogError("SoulStoneDissolveNetTask is null or error !");
			}
		};
		soulStoneDissolveNetTask.Start();
	}
}
