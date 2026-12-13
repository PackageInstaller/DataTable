using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RiftYongBingButtonUIController : UIControllerBase
{
	private Vector2 m_pivot;

	private bool m_hasYongBing;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buttonEx;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_buttonEx", OnButtonClick);
	}

	public void UpdateItemByBookId(int _1, Vector2 _1)
	{
		m_pivot = _1;
		m_hasYongBing = false;
		gameObject.SetActiveSafely(_1: false);
		List<int> list = new List<int>();
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(_1);
		if (configDataRiftBookInfo == null)
		{
			return;
		}
		list.AddRange(configDataRiftBookInfo.Chapters);
		list.AddRange(configDataRiftBookInfo.HardChapters);
		foreach (int item in list)
		{
			if (IsChapterHasYongBing(item))
			{
				m_hasYongBing = true;
				gameObject.SetActiveSafely(_1: true);
				break;
			}
		}
	}

	public void UpdateItemByChapterId(int _1, Vector2 _1)
	{
		m_pivot = _1;
		m_hasYongBing = false;
		gameObject.SetActiveSafely(_1: false);
		if (IsChapterHasYongBing(_1))
		{
			m_hasYongBing = true;
			gameObject.SetActiveSafely(_1: true);
		}
	}

	private bool IsChapterHasYongBing(int _1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		if (configDataRiftChapterInfo == null)
		{
			return false;
		}
		foreach (int riftSectionId in configDataRiftChapterInfo.RiftSectionIds)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(riftSectionId);
			if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.RiftLevelInfo != null && RiftYongBingPanelUITask.HasYongBingPool(configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId))
			{
				return true;
			}
		}
		return false;
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (m_hasYongBing)
		{
			RiftYongBingPanelUITask.StartUITask(m_pivot, gameObject);
		}
	}
}
