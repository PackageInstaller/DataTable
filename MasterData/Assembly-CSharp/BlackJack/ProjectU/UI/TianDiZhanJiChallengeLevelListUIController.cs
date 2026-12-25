using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeLevelListUIController : UIControllerBase
{
	private readonly List<TianDiZhanJiChallengeBigLevelUIController> m_bigLevelList = new List<TianDiZhanJiChallengeBigLevelUIController>();

	private readonly List<TianDiZhanJiChallengeSmallLevelUIController> m_smallLevelList = new List<TianDiZhanJiChallengeSmallLevelUIController>();

	private readonly GameObjectPool<TianDiZhanJiChallengeBigLevelUIController> m_bigLevelPool = new GameObjectPool<TianDiZhanJiChallengeBigLevelUIController>();

	private readonly GameObjectPool<TianDiZhanJiChallengeSmallLevelUIController> m_smallLevelPool = new GameObjectPool<TianDiZhanJiChallengeSmallLevelUIController>();

	private readonly GameObjectPoolIns m_line1Pool = new GameObjectPoolIns();

	private readonly GameObjectPoolIns m_line2Pool = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./ViewPort", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_viewPort;

	[AutoBind("./ViewPort/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_content;

	[AutoBind("./ViewPort/ItemGroup/ItemLittle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_smallLevelItem;

	[AutoBind("./ViewPort/ItemGroup/ItemBig", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bigLevelItem;

	[AutoBind("./ViewPort/ItemGroup/LineGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_line1;

	[AutoBind("./ViewPort/ItemGroup/LineGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_line2;

	private const float Line1XOffset = 31.3f;

	private const float Line2XOffset = 99.45f;

	private const float BigLevelFirstPos = 309.85f;

	private const float SmallLevelFirstPos = 207.7f;

	private const float LevelItemGap = 396.85f;

	public event Action<int> EventOnSelectLevel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bigLevelItem.SetActiveSafely(p2: false);
		m_bigLevelPool.Setup(m_bigLevelItem, m_content.gameObject);
		m_smallLevelItem.SetActiveSafely(p2: false);
		m_smallLevelPool.Setup(m_smallLevelItem, m_content.gameObject);
		m_line1.SetActiveSafely(p2: false);
		m_line1Pool.Setup(m_line1, m_content.gameObject);
		m_line2.SetActiveSafely(p2: false);
		m_line2Pool.Setup(m_line2, m_content.gameObject);
	}

	public void RefreshView(ConfigDataTianDiZhanJiEntryInfo p1)
	{
		RepeatedField<int> challengeLevelIds = p1.ChallengeLevelIds;
		m_bigLevelPool.Deactive();
		m_smallLevelPool.Deactive();
		m_line1Pool.Deactive();
		m_line2Pool.Deactive();
		m_smallLevelList.Clear();
		m_bigLevelList.Clear();
		TianDiZhanJiChallengeLeveType tianDiZhanJiChallengeLeveType = TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_None;
		ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(challengeLevelIds.get_Item(0));
		float num = float.NegativeInfinity;
		foreach (int item in challengeLevelIds)
		{
			ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(item);
			if (tianDiZhanJiChallengeLeveType != TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_None)
			{
				if (tianDiZhanJiChallengeLeveType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Small && configDataTianDiZhanJiChallengeLevelInfo.ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Big)
				{
					RectTransform obj = m_line1Pool.Allocate(out var _).transform as RectTransform;
					obj.SetAsFirstSibling();
					obj.SetAnchoredPositionX(num + 31.3f);
				}
				else if (tianDiZhanJiChallengeLeveType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Big && configDataTianDiZhanJiChallengeLevelInfo.ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Small)
				{
					RectTransform obj2 = m_line2Pool.Allocate(out var _).transform as RectTransform;
					obj2.SetAsFirstSibling();
					obj2.SetAnchoredPositionX(num + 99.45f);
				}
			}
			if (configDataTianDiZhanJiChallengeLevelInfo.ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Small)
			{
				TianDiZhanJiChallengeSmallLevelUIController tianDiZhanJiChallengeSmallLevelUIController = m_smallLevelPool.Allocate(out var p4);
				tianDiZhanJiChallengeSmallLevelUIController.RefreshView(item, TianDiZhanJiUtils.IsChanllengeLevelUnlock(item), TianDiZhanJiUtils.CanChanllengeLevelSweep(item));
				if (p4)
				{
					tianDiZhanJiChallengeSmallLevelUIController.SetButtonClickListener("m_button", OnSmallLevelClick);
				}
				(tianDiZhanJiChallengeSmallLevelUIController.transform as RectTransform).SetAsLastSibling();
				num = ((num != float.NegativeInfinity) ? (num += 396.85f) : 207.7f);
				m_smallLevelList.Add(tianDiZhanJiChallengeSmallLevelUIController);
			}
			else if (configDataTianDiZhanJiChallengeLevelInfo.ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Big)
			{
				TianDiZhanJiChallengeBigLevelUIController tianDiZhanJiChallengeBigLevelUIController = m_bigLevelPool.Allocate(out var p5);
				tianDiZhanJiChallengeBigLevelUIController.RefreshView(item, TianDiZhanJiUtils.IsChanllengeLevelUnlock(item), TianDiZhanJiUtils.GetChanllengeLevelScore(item));
				if (p5)
				{
					tianDiZhanJiChallengeBigLevelUIController.SetButtonClickListener("m_button", OnBigLevelClick);
				}
				(tianDiZhanJiChallengeBigLevelUIController.transform as RectTransform).SetAsLastSibling();
				num = ((num != float.NegativeInfinity) ? (num += 396.85f) : 309.85f);
				m_bigLevelList.Add(tianDiZhanJiChallengeBigLevelUIController);
			}
			tianDiZhanJiChallengeLeveType = configDataTianDiZhanJiChallengeLevelInfo.ChallengeType;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_content);
	}

	public void SetSelectedLevel(int p1)
	{
		foreach (TianDiZhanJiChallengeBigLevelUIController bigLevel in m_bigLevelList)
		{
			bigLevel.SetSelected(bigLevel.GetLevelId() == p1);
		}
		foreach (TianDiZhanJiChallengeSmallLevelUIController smallLevel in m_smallLevelList)
		{
			smallLevel.SetSelected(smallLevel.GetLevelId() == p1);
		}
	}

	public void KeepSelectedLevelInCenter(int p1)
	{
		float width = m_viewPort.rect.width;
		float width2 = m_scrollRect.content.rect.width;
		float x = GetLevelItemPos(p1).x;
		float value = width / 2f - x;
		value = Mathf.Clamp(value, (width2 > width) ? (width - width2) : 0f, 0f);
		m_scrollRect.content.anchoredPosition = new Vector2(value - width / 2f, 0f);
	}

	private void OnBigLevelClick(UIControllerBase p1)
	{
		TianDiZhanJiChallengeBigLevelUIController tianDiZhanJiChallengeBigLevelUIController = p1 as TianDiZhanJiChallengeBigLevelUIController;
		if (EventOnSelectLevel != null)
		{
			EventOnSelectLevel(tianDiZhanJiChallengeBigLevelUIController.GetLevelId());
		}
	}

	private void OnSmallLevelClick(UIControllerBase p1)
	{
		TianDiZhanJiChallengeSmallLevelUIController tianDiZhanJiChallengeSmallLevelUIController = p1 as TianDiZhanJiChallengeSmallLevelUIController;
		if (EventOnSelectLevel != null)
		{
			EventOnSelectLevel(tianDiZhanJiChallengeSmallLevelUIController.GetLevelId());
		}
	}

	private Vector3 GetLevelItemPos(int p1)
	{
		foreach (TianDiZhanJiChallengeBigLevelUIController bigLevel in m_bigLevelList)
		{
			if (bigLevel.GetLevelId() == p1)
			{
				return (bigLevel.transform as RectTransform).anchoredPosition;
			}
		}
		foreach (TianDiZhanJiChallengeSmallLevelUIController smallLevel in m_smallLevelList)
		{
			if (smallLevel.GetLevelId() == p1)
			{
				return (smallLevel.transform as RectTransform).anchoredPosition;
			}
		}
		return Vector3.zero;
	}
}
