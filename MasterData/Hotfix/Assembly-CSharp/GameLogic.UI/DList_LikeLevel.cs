using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_LikeLevel : DynamicListBase
{
	public GameObject uiObj_leftTip;

	public GameObject uiObj_rightTip;

	private ArchiveModel _model;

	public override void InitList()
	{
		_model = Singleton<DataModelManager>.Get().ReferModel<ArchiveModel>();
		if (_model != null)
		{
			InitList(GlobalConfig.CHARACTER_LIKE_MAX);
		}
	}

	public void ResetDList()
	{
		if (_model != null)
		{
			ResetList(GlobalConfig.CHARACTER_LIKE_MAX);
		}
	}

	protected override void SetMoreTip(bool start, bool end)
	{
		GLMisc.SetActive(uiObj_leftTip, !start);
		GLMisc.SetActive(uiObj_rightTip, !end);
	}

	public void RefreshSelect()
	{
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		int like = _model.CurrentBuddy.Archive.Like;
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_likeLevel uIComponent_likeLevel = gameObject.GetComponent<UIComponent_likeLevel>();
			if (uIComponent_likeLevel == null)
			{
				uIComponent_likeLevel = gameObject.AddComponent<UIComponent_likeLevel>();
			}
			int num = startData + i;
			if (num >= 0 && num < GlobalConfig.CHARACTER_LIKE_MAX)
			{
				uIComponent_likeLevel.RefreshData(num + 1, like, (int id) =>
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_LikePreview_SelectLevel>()?.Invoke(id);
					RefreshSelect();
				});
				GLMisc.SetActive(gameObject, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
