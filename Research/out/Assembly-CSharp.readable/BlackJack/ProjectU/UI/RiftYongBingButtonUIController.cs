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

	public void UpdateItemByBookId(int p1, Vector2 p2)
	{
		m_pivot = p2;
		m_hasYongBing = false;
		gameObject.SetActiveSafely(p2: false);
		List<int> list = new List<int>();
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(p1);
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
				gameObject.SetActiveSafely(p2: true);
				break;
			}
		}
	}

	public void UpdateItemByChapterId(int p1, Vector2 p2)
	{
		m_pivot = p2;
		m_hasYongBing = false;
		gameObject.SetActiveSafely(p2: false);
		if (IsChapterHasYongBing(p1))
		{
			m_hasYongBing = true;
			gameObject.SetActiveSafely(p2: true);
		}
	}

	private bool IsChapterHasYongBing(int p1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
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

	private void OnButtonClick(UIControllerBase p1)
	{
		if (m_hasYongBing)
		{
			RiftYongBingPanelUITask.StartUITask(m_pivot, gameObject);
		}
	}
}
