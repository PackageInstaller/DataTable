using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BaseDrawCardSceneCtrl : HotBehaviour
{
	public Image DrawTenBtnImg;

	public Image DrawOneBtnImg;

	public Text CountsTenText;

	public Text CountsOneText;

	public Text RemainingTime;

	public Text FiveStarConut;

	public Text RemainSeconds;

	protected long _endTime;

	protected string _no5StarRecordGroupId;

	protected ResourceContainer _resContainer;

	protected int _poolId;

	protected bool _isUpPool = true;

	protected DrawCardScene _drawCardScene;

	public IReadOnlyDictionary<string, string> _poolConfig = new Dictionary<string, string>();

	public static BaseDrawCardSceneCtrl GetPanel(Transform parent, int poolId)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardPoolConfig.get_Item(poolId);
		if (readOnlyDictionary.get_Item("is_use_universal_prefab").ToString() == "1")
		{
			BaseDrawCardSceneCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/DrawCard/GachaPanel/UniversalDrawCardScene.prefab", -1, string.Empty).GetHotComponent<BaseDrawCardSceneCtrl>();
			Common.InitFullRect(hotComponent.transform);
			return hotComponent;
		}
		string text = readOnlyDictionary.get_Item("prefab_path");
		BaseDrawCardSceneCtrl hotComponent2 = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/DrawCard/GachaPanel/" + text + ".prefab", -1, string.Empty).GetHotComponent<BaseDrawCardSceneCtrl>();
		Common.InitFullRect(hotComponent2.transform);
		return hotComponent2;
	}

	private void OnEnable()
	{
		ClientCache.GetPlayerDataContainer().OnDrawCardTimeChanged += RefreshDrawCardTime;
		ClientCache.GetPlayerDataContainer().OnFiveCardNo += Refresh5StarLeftCount;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnDrawCardTimeChanged -= RefreshDrawCardTime;
		ClientCache.GetPlayerDataContainer().OnFiveCardNo -= Refresh5StarLeftCount;
	}

	public virtual void Show(DrawCardScene drawCardScene, int drawCardPoolId)
	{
		_poolConfig = LogicCache.DicCardPoolConfig.get_Item(drawCardPoolId);
		_drawCardScene = drawCardScene;
		_poolId = drawCardPoolId;
		_resContainer = ClientCache.GetResourceContainer();
		_no5StarRecordGroupId = LogicCache.DicCardPoolConfig.get_Item(_poolId).get_Item("no_5star_record_group");
		if (LocalPlayer.inst.model.drawCardEndTimeDic.ContainsKey(_poolId))
		{
			_endTime = LocalPlayer.inst.model.drawCardEndTimeDic.get_Item(_poolId);
		}
		RefreshDrawCardTime(LocalPlayer.inst.model.common_cardTimes);
		RefreshDrawBtn();
		Refresh5StarLeftCount(LocalPlayer.inst.model.pool_no_5star_count);
		if ((object)RemainingTime != null)
		{
			RemainingTime.transform.parent.gameObject.SetActive(value: false);
		}
	}

	public virtual void RefreshUI()
	{
		RefreshDrawCardTime(LocalPlayer.inst.model.common_cardTimes);
		RefreshDrawBtn();
		Refresh5StarLeftCount(LocalPlayer.inst.model.pool_no_5star_count);
	}

	protected virtual void RefreshDrawCardTime(int times)
	{
		if (!(RemainingTime == null))
		{
			RemainingTime.text = HotBehaviour.LANG("1259") + "    " + times;
		}
	}

	protected virtual void Refresh5StarLeftCount(Dictionary<string, object> dic)
	{
		if (!(FiveStarConut == null))
		{
			if (!dic.ContainsKey(_no5StarRecordGroupId))
			{
				FiveStarConut.text = "0/" + _drawCardScene.PoolNo5starMax;
			}
			else
			{
				FiveStarConut.text = dic.get_Item(_no5StarRecordGroupId).ToString() + "/" + _drawCardScene.PoolNo5starMax;
			}
		}
	}

	protected IEnumerator ShowCD()
	{
		string biggerThanOneHour = HotBehaviour.LANG("1109") + HotBehaviour.LANG("1527");
		string littleThanOneHour = HotBehaviour.LANG("1109") + HotBehaviour.LANG("2060");
		while (true)
		{
			int deltaS = (int)(_endTime - RpcClient.inst.ServerTime);
			if (deltaS / 3600 > 0)
			{
				RemainSeconds.text = string.Format(biggerThanOneHour, (deltaS / 86400).ToString(), (deltaS % 86400 / 3600).ToString("00"));
			}
			else if (deltaS > 0)
			{
				RemainSeconds.text = string.Format(littleThanOneHour, (deltaS % 3600 / 60).ToString("00"));
			}
			else
			{
				StopCoroutine(ShowCD());
				RemainSeconds.text = string.Format(littleThanOneHour, 0);
			}
			yield return new WaitForSeconds(1f);
		}
	}

	public virtual void RefreshDrawBtn()
	{
		if (_resContainer.CheckResEnoughById(9002, 10))
		{
			WMResourcesHelper.LoadSpriteToImage(DrawTenBtnImg, "ProbabilityExplainDialog", "ui-ckzt-xd");
			CountsTenText.text = $"<color=#f1e9d8>{10}</color>";
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(DrawTenBtnImg, "ProbabilityExplainDialog", "ui-ckzt-xd");
			CountsTenText.text = $"<color=#ff4646>{10}</color>";
		}
		if (_resContainer.CheckResEnoughById(9002, 1))
		{
			WMResourcesHelper.LoadSpriteToImage(DrawOneBtnImg, "ProbabilityExplainDialog", "ui-ckzt-xd");
			CountsOneText.text = $"<color=#f1e9d8>{1}</color>";
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(DrawOneBtnImg, "ProbabilityExplainDialog", "ui-ckzt-xd");
			CountsOneText.text = $"<color=#ff4646>{1}</color>";
		}
	}

	public virtual void OnClickDrawCardBtn()
	{
		if (_endTime != 0 && _endTime - RpcClient.inst.ServerTime <= 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1684"));
			return;
		}
		if (LocalPlayer.inst.model.common_cardTimes < 1)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("569"));
			return;
		}
		WantToDrawCardByUseRes(9002, 1, (bool useRes) =>
		{
			if (useRes)
			{
				DrawCard("main.logic_draw_card.on_lmb_getOneCard", 1);
			}
		});
	}

	public virtual void OnClickDrawTenCardBtn()
	{
		if (_endTime != 0 && _endTime - RpcClient.inst.ServerTime <= 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1684"));
			return;
		}
		if (LocalPlayer.inst.model.common_cardTimes < 10)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("570"));
			return;
		}
		WantToDrawCardByUseRes(9002, 10, (bool useRes) =>
		{
			if (useRes)
			{
				DrawCard("main.logic_draw_card.on_lmb_getTenCard", 10);
			}
		});
	}

	protected void WantToDrawCardByUseRes(int resId, int resNum, CallBackBool useResCallBack)
	{
		if (_resContainer.CheckResEnoughById(resId, resNum))
		{
			useResCallBack?.Invoke(value: true);
			return;
		}
		int num = (int)_resContainer.GetResById(resId).r_num;
		int num2 = resNum - num;
		int needXydNum = _drawCardScene.Draw1CostXyd * num2;
		string format = ((resId != 9001) ? HotBehaviour.LANG("2038") : HotBehaviour.LANG("2035"));
		AlertManager.ShowModal(string.Format(format, num2, needXydNum), () =>
		{
			if (_resContainer.CheckResEnoughById(4002, needXydNum))
			{
				useResCallBack?.Invoke(value: true);
			}
			else
			{
				long r_num = _resContainer.GetResById(4002).r_num;
				int needFwzNum = Mathf.CeilToInt((needXydNum - (int)r_num) / _drawCardScene.Rate);
				AlertManager.ShowModal(string.Format(HotBehaviour.LANG("2036"), needFwzNum), () =>
				{
					if (_resContainer.CheckResEnoughById(4003, needFwzNum))
					{
						useResCallBack?.Invoke(value: true);
					}
					else
					{
						AlertManager.ShowModal(HotBehaviour.LANG("2037"), () =>
						{
							GotoManager.CheckGotoCondition(GotoType.Shop, "1", null);
						}, null, string.Empty, string.Empty);
					}
				}, null, string.Empty, string.Empty);
			}
		}, null, string.Empty, string.Empty);
		useResCallBack?.Invoke(value: false);
	}

	protected virtual void DrawCard(string cmd, int number)
	{
		if (_drawCardScene.IsInDrawCard)
		{
			return;
		}
		_drawCardScene.IsInDrawCard = true;
		Sequence s = DOTween.Sequence();
		Dictionary<string, object> sendDic = new Dictionary<string, object>();
		sendDic.set_Item("poolId", (object)_poolId);
		_drawCardScene.BlackMask.blocksRaycasts = true;
		s.Append(_drawCardScene.BlackMask.DOFade(1f, 0.5f).OnComplete(() =>
		{
			RpcClient.inst.RpcWait(cmd, sendDic, (object rst) =>
			{
				if (rst == null)
				{
					_drawCardScene.IsInDrawCard = false;
					_drawCardScene.BlackMask.DOFade(0f, 0.1f);
					_drawCardScene.BlackMask.blocksRaycasts = false;
					Debug.LogError("2没有抽到卡");
				}
				else
				{
					bool isTen = number == 10;
					Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
					if (dictionary.Count == 0)
					{
						_drawCardScene.IsInDrawCard = false;
						_drawCardScene.BlackMask.DOFade(0f, 0.1f);
						_drawCardScene.BlackMask.blocksRaycasts = false;
						Debug.LogError("3没有抽到卡");
					}
					else
					{
						if (dictionary.ContainsKey("commonCardTotalTime"))
						{
							LocalPlayer.inst.model.common_card_totalTime = int.Parse(dictionary.get_Item("commonCardTotalTime").ToString());
						}
						HideDrawCardScene(hide: true);
						Dictionary<string, object> cardDic = dictionary.get_Item("cardId") as Dictionary<string, object>;
						DrawCardHelper.GetDrawCardDataFromNetInfo(cardDic, (bool isDrawAgain) =>
						{
							HideDrawCardScene(hide: false);
							_drawCardScene.IsInDrawCard = false;
							_drawCardScene.BlackMask.DOFade(0f, 0.1f);
							_drawCardScene.BlackMask.blocksRaycasts = false;
							if (isDrawAgain)
							{
								if (isTen)
								{
									OnClickDrawTenCardBtn();
								}
								else
								{
									Debug.LogError("DrawFreeCardScene: Shouldn't draw one card again, please check!");
								}
							}
						}, isTen);
						_drawCardScene.AfterDrawCardRefresh(_poolId);
					}
				}
			}, (string err) =>
			{
				_drawCardScene.IsInDrawCard = false;
				_drawCardScene.BlackMask.DOFade(0f, 0.1f);
				_drawCardScene.BlackMask.blocksRaycasts = false;
				AlertManager.ShowMini(err);
			});
		}));
	}

	protected void HideDrawCardScene(bool hide)
	{
		if (_drawCardScene.content == null)
		{
			Debug.LogError("抽卡场景报错：_drawCardSceneContent == null");
		}
		_drawCardScene.content.localScale = ((!hide) ? Vector3.one : new Vector3(0f, 1f, 0f));
	}

	public void OnClickPropDes()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.set_Item("Draw_Card_Type", _poolId);
		RpcClient.inst.RpcWait("main.logic_draw_card.on_propDesCard", dictionary, (object rst) =>
		{
			if (rst == null)
			{
				Debug.LogError("2没有拿到数据");
			}
			else
			{
				string title = LogicCache.DicCardPoolConfig.get_Item(_poolId).get_Item("description_panel_title");
				string text = LogicCache.DicCardPoolConfig.get_Item(_poolId).get_Item("tip");
				string text2 = LogicCache.DicCardPoolConfig.get_Item(_poolId).get_Item("repeat_to_get");
				string text3 = text.Replace("\\n", "\n");
				string tipStrT = text2.Replace("\\n", "\n");
				string tipStr = text3;
				ProbabilityExplainDialogV2.GetDialog().Show(rst, tipStr, tipStrT, title, _isUpPool);
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	protected void LoadCardTag(int cardId, Transform[] TagGroup)
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardConfig = LogicCache.DicCardConfig;
		string text = dicCardConfig.get_Item(cardId).get_Item("tag_arr");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(';');
		string text2 = dicCardConfig.get_Item(cardId).get_Item("tag_color");
		if (string.IsNullOrEmpty(text2))
		{
			text2 = "#464d9b";
		}
		string text3 = dicCardConfig.get_Item(cardId).get_Item("tag_size");
		float num = 0f;
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = 0;
			if (num2 >= TagGroup.Length)
			{
				Debug.LogError("标签数大于group的二倍");
				break;
			}
			if (num > 280f)
			{
				num2 = 1;
			}
			Transform parent = TagGroup[num2];
			DrawCardTagCtrl item = DrawCardTagCtrl.GetItem(parent);
			if (!string.IsNullOrEmpty(text3))
			{
				string[] array2 = text3.Split(';');
				item.Show(text2, HotBehaviour.LANG(array[i]), int.Parse(array2[0]), int.Parse(array2[1]));
			}
			else
			{
				item.Show(text2, HotBehaviour.LANG(array[i]));
			}
			num += item.GetComponent<RectTransform>().sizeDelta.x;
		}
	}

	public void OpenRecord()
	{
		int cardPool = int.Parse(LogicCache.DicCardPoolConfig.get_Item(_poolId).get_Item("pool_type"));
		GetDrawCardRecordCtrl.GetDialog().Init((CardPool)cardPool);
	}
}
