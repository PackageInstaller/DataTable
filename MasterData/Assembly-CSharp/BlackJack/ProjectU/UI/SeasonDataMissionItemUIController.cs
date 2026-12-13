using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonDataMissionItemUIController : UIControllerBase
{
	private readonly List<List<BagItem>> m_rewardItems = new List<List<BagItem>>();

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionDesc;

	[AutoBind("./WinPointGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_decorateItem1State;

	[AutoBind("./ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_decorateItem1;

	[AutoBind("./ItemGroup/Item1/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_decorateValue1;

	[AutoBind("./ItemGroup/Item1/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_decorateIcon1;

	[AutoBind("./ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_decorateItem2State;

	[AutoBind("./ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_decorateItem2;

	[AutoBind("./ItemGroup/Item2/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_decorateValue2;

	[AutoBind("./ItemGroup/Item2/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_decorateIcon2;

	[AutoBind("./ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_decorateItem3State;

	[AutoBind("./ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_decorateItem3;

	[AutoBind("./ItemGroup/Item3/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_decorateValue3;

	[AutoBind("./ItemGroup/Item3/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_decorateIcon3;

	public Action<int> ActionOnItemClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_decorateItem1.AddClickListener(() =>
		{
			OnDecorateBtnClick(0);
		});
		m_decorateItem2.AddClickListener(() =>
		{
			OnDecorateBtnClick(1);
		});
		m_decorateItem3.AddClickListener(() =>
		{
			OnDecorateBtnClick(2);
		});
	}

	public void FillInfo(int _1, int _1, int _1)
	{
		ConfigDataPeakArenaCharEliteTaskInfo configDataPeakArenaCharEliteTaskInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaCharEliteTaskInfo(_1);
		m_missionDesc.SetTextSafely(configDataPeakArenaCharEliteTaskInfo.Descript);
		m_decorateValue1.SetTextSafely(configDataPeakArenaCharEliteTaskInfo.TargetNum.ElementAtOrDefault(0));
		m_decorateValue2.SetTextSafely(configDataPeakArenaCharEliteTaskInfo.TargetNum.ElementAtOrDefault(1));
		m_decorateValue3.SetTextSafely(configDataPeakArenaCharEliteTaskInfo.TargetNum.ElementAtOrDefault(2));
		int num = GameStaticVar.gamePlayer._0024iXD(_1)?._0024Akb(configDataPeakArenaCharEliteTaskInfo.TaskType) ?? 0;
		int count = configDataPeakArenaCharEliteTaskInfo.TargetNum.Count;
		RectTransform rectTransform = m_progressBar.rectTransform;
		float width = rectTransform.rect.width;
		RectTransform[] array = new RectTransform[3]
		{
			m_decorateItem1.transform as RectTransform,
			m_decorateItem2.transform as RectTransform,
			m_decorateItem3.transform as RectTransform
		};
		for (int i = 0; i < Mathf.Min(count, array.Length); i++)
		{
			if (array[i] != null)
			{
				RectTransform rectTransform2 = array[i];
				float num2 = ((float)i + 1f) / (float)count;
				if (rectTransform2 != null)
				{
					Vector3 position = new Vector3(num2 * width - 0.5f * width, 0f, 0f);
					Vector3 position2 = rectTransform.TransformPoint(position);
					Vector3 vector = rectTransform2.parent.InverseTransformPoint(position2);
					Vector3 localPosition = rectTransform2.localPosition;
					localPosition.x = vector.x;
					rectTransform2.localPosition = localPosition;
				}
			}
		}
		float fillAmount = 0f;
		if (count > 0)
		{
			int num3 = configDataPeakArenaCharEliteTaskInfo.TargetNum.get_Item(count - 1);
			if (num >= num3)
			{
				fillAmount = 1f;
			}
			else
			{
				int num4 = 0;
				for (int j = 0; j < count; j++)
				{
					if (num < configDataPeakArenaCharEliteTaskInfo.TargetNum.get_Item(j))
					{
						num4 = j;
						break;
					}
				}
				int num5 = ((num4 > 0) ? configDataPeakArenaCharEliteTaskInfo.TargetNum.get_Item(num4 - 1) : 0);
				float num6 = (float)num4 * 1f / (float)count;
				float num7 = ((float)num4 + 1f) / (float)count;
				int num8 = configDataPeakArenaCharEliteTaskInfo.TargetNum.get_Item(num4);
				float num9 = ((num8 > num5) ? ((float)(num - num5) / (float)(num8 - num5)) : 0f);
				fillAmount = num6 + num9 * (num7 - num6);
			}
		}
		m_progressBar.fillAmount = fillAmount;
		m_decorateItem1State.SetToUIStateExtra((num >= configDataPeakArenaCharEliteTaskInfo.TargetNum.ElementAtOrDefault(0)) ? "Got" : "Normal");
		m_decorateItem2State.SetToUIStateExtra((num >= configDataPeakArenaCharEliteTaskInfo.TargetNum.ElementAtOrDefault(1)) ? "Got" : "Normal");
		m_decorateItem3State.SetToUIStateExtra((num >= configDataPeakArenaCharEliteTaskInfo.TargetNum.ElementAtOrDefault(2)) ? "Got" : "Normal");
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return;
		}
		m_rewardItems.Clear();
		foreach (int giveElitePoint in configDataPeakArenaCharEliteTaskInfo.GiveElitePoints)
		{
			m_rewardItems.Add(new List<BagItem>
			{
				new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, giveElitePoint)
			});
		}
		Image decorateIcon = m_decorateIcon1;
		Image decorateIcon2 = m_decorateIcon2;
		Sprite sprite = (m_decorateIcon3.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		Sprite sprite3 = (decorateIcon2.sprite = sprite);
		decorateIcon.sprite = sprite3;
	}

	private void OnDecorateBtnClick(int _1)
	{
		PreviewRewardUITask.StartUITask(null, m_rewardItems.get_Item(_1));
		ActionOnItemClick?.Invoke(_1);
	}
}
