using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIComponent_GachaPoolItem : MonoBehaviour
{
	public UITexture texture_bg;

	public UILabel label_name;

	[Header("额外信息")]
	public Transform trans_extra;

	public UILabel label_extra;

	[Header("Up")]
	public Transform trans_up;

	public UILabel label_poolDesc;

	public Transform trans_select;

	public Transform trans_red;

	public GameObject uiObj_element;

	public UI2DSprite uiSprite_element;

	public GameObject uiObj_type;

	public UILabel uiLabel_type;

	public GameObject uiObj_limit;

	private Action _clickAction;

	public GameData_GachaDetail GachaDetailData;

	public void RefreshData(GameData_GachaDetail gachaDetail, ProtoData_Gacha__getPool poolData, Action action)
	{
		GachaDetailData = gachaDetail;
		if (gachaDetail == null)
		{
			return;
		}
		_clickAction = action;
		GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture(gachaDetail.textureSmall, "Gacha/Pool"));
		if (gachaDetail.nameShow == 1)
		{
			GLMisc.SetText(label_name, gachaDetail.name);
			string[] array = gachaDetail.namePosition.Split(";");
			if (array.Length >= 2)
			{
				label_name.transform.localPosition = new Vector3(Convert.ToInt32(array[0]), Convert.ToInt32(array[1]));
			}
		}
		else
		{
			GLMisc.SetText(label_name, string.Empty);
		}
		if (!string.IsNullOrEmpty(gachaDetail.poolDesc))
		{
			GLMisc.SetActive(trans_up, in_enable: true);
			GLMisc.SetText(label_poolDesc, gachaDetail.poolDesc);
		}
		else
		{
			GLMisc.SetActive(trans_up, in_enable: false);
		}
		RefreshExtraInfo(gachaDetail, poolData);
		GLMisc.SetActive(uiObj_limit, gachaDetail.limit == 1);
		if (gachaDetail.element > 0)
		{
			GLMisc.SetActive(uiObj_element, in_enable: true);
			RefreshElement(gachaDetail.element);
		}
		else
		{
			GLMisc.SetActive(uiObj_element, in_enable: false);
		}
		if (gachaDetail.flag == 3 || gachaDetail.flag == 4 || gachaDetail.flag == 5)
		{
			GLMisc.SetActive(uiObj_type, in_enable: true);
			RefreshType(gachaDetail.flag);
		}
		else
		{
			GLMisc.SetActive(uiObj_type, in_enable: false);
		}
	}

	public void RefreshSelect(bool isSelect)
	{
		if (isSelect)
		{
			GLMisc.SetActive(trans_select, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(trans_select, in_enable: false);
		}
	}

	public void RefreshSize(float rate)
	{
		transform.localScale = new Vector3(rate, rate, rate);
	}

	private void RefreshExtraInfo(GameData_GachaDetail gachaDetail, ProtoData_Gacha__getPool poolData)
	{
		GameTimer.ClearOnce("GachaPoolItem_Open" + gachaDetail.ID, ignoreAction: true);
		GLMisc.SetActive(trans_extra, in_enable: false);
		GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(gachaDetail.detailId);
		if (data == null)
		{
			return;
		}
		if (gachaDetail.flag == 1)
		{
			GLMisc.SetActive(trans_extra, in_enable: true);
			int num = ((poolData != null) ? poolData.count : 0);
			int maxLotteryCount = data.maxLotteryCount;
			GLMisc.SetText(label_extra, GLMisc.StringText("UI_GachaText1", (maxLotteryCount - num).ToString(), maxLotteryCount.ToString()));
			return;
		}
		if (GachaDailyLimit.HasDailyLimit(gachaDetail.detailId))
		{
			GLMisc.SetActive(trans_extra, in_enable: true);
			int dailyRemainCount = GachaDailyLimit.GetDailyRemainCount(gachaDetail.detailId);
			int dailyMaxCount = GachaDailyLimit.GetDailyMaxCount(gachaDetail.detailId);
			GLMisc.SetText(label_extra, GLMisc.StringText("UI_GachaText1", dailyRemainCount.ToString(), dailyMaxCount.ToString()));
			return;
		}
		DateTime dateTime = GLMisc.ParseTimeFormStr(data.startDate);
		DateTime dateTime2 = GLMisc.ParseTimeFormStr(data.endDate);
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		if (serverTime_dt < dateTime)
		{
			GLMisc.SetActive(trans_extra, in_enable: true);
			TimeSpan openTime = dateTime - serverTime_dt;
			float val = (float)openTime.TotalSeconds;
			GameTimer.CreateOnce("GachaPoolItem_Open" + gachaDetail.ID, Math.Max(1f, val), (float pass, float delta) =>
			{
				TimeSpan timeSpan2 = TimeSpan.FromSeconds(pass);
				TimeSpan timeSpan3 = openTime - timeSpan2;
				GLMisc.SetText(label_extra, GLMisc.StringText("UI_GachaText3", $"{timeSpan3.Hours:D2}:{timeSpan3.Minutes:D2}:{timeSpan3.Seconds:D2}"));
			}, () =>
			{
				RefreshExtraInfo(gachaDetail, poolData);
				Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_RefreshPoolOpen>()?.Invoke(gachaDetail.ID);
			});
			GLMisc.SetText(label_extra, GLMisc.StringText("UI_GachaText3", $"{openTime.Hours:D2}:{openTime.Minutes:D2}:{openTime.Seconds:D2}"));
		}
		else
		{
			TimeSpan timeSpan = dateTime2 - serverTime_dt;
			if (timeSpan.Days < 30)
			{
				GLMisc.SetActive(trans_extra, in_enable: true);
				GLMisc.SetText(label_extra, GLMisc.StringText("UI_GachaText2", (timeSpan.Days + 1).ToString()));
			}
		}
	}

	public void RefreshRedPoint(bool isRed)
	{
		GLMisc.SetRedPoint(trans_red, isRed, 220, 110);
	}

	public void RefreshType(int type)
	{
		switch (type)
		{
		case 3:
		case 5:
			uiLabel_type.text = Localization.Get("UI_FunctionNameText40");
			break;
		case 4:
			uiLabel_type.text = Localization.Get("UI_FunctionNameText36");
			break;
		default:
			uiLabel_type.text = string.Empty;
			break;
		}
	}

	public void RefreshElement(int element)
	{
		Color elementColor = CommonColor.GetElementColor(element);
		uiSprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + element);
		uiSprite_element.color = elementColor;
	}

	public void CB_ClickGacha()
	{
		_clickAction?.Invoke();
	}
}
