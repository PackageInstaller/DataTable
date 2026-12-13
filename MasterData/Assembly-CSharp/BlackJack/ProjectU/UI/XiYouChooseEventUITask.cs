using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouChooseEventUITask(string _1) : UITask(typeof(XiYouChooseEventUITask).Name)
{
	private const string ParamKeyEventInfo = "ParamKeyEventInfo";

	private XiYouChooseEventUIController m_mainCtrl;

	private XiyouChooseEventInfo m_eventInfo;

	private bool m_duringConfirmChoose;

	private List<int> m_tempCardList;

	private readonly List<int> m_tempParamList = new List<int>(8);

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouChooseEvent",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRiverPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouChooseEvent",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouChooseEventUIController"),
			m_ctrlName = "XiYouChooseEventUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, XiyouChooseEventInfo _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouChooseEventUITask).Name);
		uIIntentReturnable.SetParam("ParamKeyEventInfo", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XiYouChooseEventUIController;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnClickClose);
		m_mainCtrl.EventOnConfirm += EventOnClickConfirm;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_eventInfo);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnResume(_1, _1);
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_eventInfo = uIIntentCustom.GetClassParam<XiyouChooseEventInfo>("ParamKeyEventInfo");
		}
	}

	private void FillOwnedCanCopyCardList(List<int> _1)
	{
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024lae();
		if (xiyouGameInfo != null && xiyouGameInfo.CardGroupInfo != null)
		{
			_1.AddRange(xiyouGameInfo.CardGroupInfo.MonsterCardIds.SelectMany((KeyValuePair<int, int> keyValuePair) => Enumerable.Repeat(keyValuePair.Key, keyValuePair.Value)));
			_1.AddRange(xiyouGameInfo.CardGroupInfo.SpellCardIds.SelectMany((KeyValuePair<int, int> keyValuePair) => Enumerable.Repeat(keyValuePair.Key, keyValuePair.Value)));
		}
	}

	private void OnClickClose(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (flag)
			{
				ReturnPrevUITask();
			}
		});
	}

	private IEnumerator ConfirmChooseCorutine(int _1)
	{
		bool isConfirmSuccess = false;
		bool isValidChoose = true;
		m_duringConfirmChoose = true;
		m_tempParamList.Clear();
		ConfigDataXiyouChooseEffectInfo chooseInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEffectInfo(_1);
		bool waitingForEnd = false;
		foreach (XiyouChooseEffectItemInfo effect in chooseInfo.EffectList)
		{
			if (effect.Type == XiyouChooseEffectType.XiyouChooseEffectType_TriggerEffect)
			{
				ConfigDataXiyouEffectInfo effectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouEffectInfo(effect.P1);
				if (effectInfo == null)
				{
					continue;
				}
				if (effectInfo.FuncType == XiyouEffectType.XiyouEffectType_CopyCardFromCardGroup)
				{
					if (m_tempCardList == null)
					{
						m_tempCardList = new List<int>(256);
						FillOwnedCanCopyCardList(m_tempCardList);
					}
					waitingForEnd = true;
					XiYouRogueBuyOrRemoveCardUITask xiYouRogueBuyOrRemoveCardUITask = XiYouRogueBuyOrRemoveCardUITask.StartUITask_BuyModel(CurrentIntent, m_tempCardList, effectInfo.P1);
					if (xiYouRogueBuyOrRemoveCardUITask != null)
					{
						xiYouRogueBuyOrRemoveCardUITask.ActionOnConfirmChoose = (Action<int[]>)Delegate.Combine(xiYouRogueBuyOrRemoveCardUITask.ActionOnConfirmChoose, (Action<int[]>)((int[] array) =>
						{
							if (array.Length == 0)
							{
								isValidChoose = false;
							}
							for (int i = 0; i < effectInfo.P1; i++)
							{
								m_tempParamList.Add((i < array.Length) ? array[i] : 0);
							}
							waitingForEnd = false;
						}));
					}
					if (!isValidChoose)
					{
						break;
					}
				}
				else if (effectInfo.FuncType == XiyouEffectType.XiyouEffectType_RemoveCard)
				{
					waitingForEnd = true;
					XiYouRogueBuyOrRemoveCardUITask xiYouRogueBuyOrRemoveCardUITask2 = XiYouRogueBuyOrRemoveCardUITask.StartUITask_RemoveModel(CurrentIntent, effectInfo.P1);
					if (xiYouRogueBuyOrRemoveCardUITask2 != null)
					{
						xiYouRogueBuyOrRemoveCardUITask2.ActionOnConfirmChoose = (Action<int[]>)Delegate.Combine(xiYouRogueBuyOrRemoveCardUITask2.ActionOnConfirmChoose, (Action<int[]>)((int[] array) =>
						{
							if (array.Length == 0)
							{
								isValidChoose = false;
							}
							for (int i = 0; i < effectInfo.P1; i++)
							{
								m_tempParamList.Add((i < array.Length) ? array[i] : 0);
							}
							waitingForEnd = false;
						}));
					}
					if (!isValidChoose)
					{
						break;
					}
				}
			}
			while (waitingForEnd)
			{
				yield return null;
			}
		}
		int num = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(m_eventInfo.EventId).XiyouEffectList.IndexOf(_1);
		if ((num >= 0) & isValidChoose)
		{
			waitingForEnd = true;
			new XiYouWayPointEventCompleteNetTask(num, m_tempParamList).Send((XiYouWayPointEventCompleteNetTask xiYouWayPointEventCompleteNetTask) =>
			{
				waitingForEnd = false;
				if (xiYouWayPointEventCompleteNetTask.Result == 0)
				{
					isConfirmSuccess = true;
				}
			});
			while (waitingForEnd)
			{
				yield return null;
			}
			if (isConfirmSuccess && chooseInfo.DialogIdId > 0)
			{
				waitingForEnd = false;
				DialogUITask.StartDialogUITask(chooseInfo.DialogIdId, DialogCallType.Normal, delegate
				{
					waitingForEnd = true;
				});
				while (waitingForEnd)
				{
					yield return null;
				}
			}
		}
		m_duringConfirmChoose = false;
		if (isConfirmSuccess)
		{
			OnClickClose(null);
			Singleton<EventManager>.Instance._0024vNb(EventID.XiYouWayPointFinish);
		}
		else
		{
			StartUpdateView();
		}
	}

	private void EventOnClickConfirm(int _1)
	{
		if (!m_duringConfirmChoose && m_eventInfo != null && ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(m_eventInfo.EventId) != null)
		{
			m_corutineHelper.StartCorutine(ConfirmChooseCorutine(_1));
		}
	}
}
