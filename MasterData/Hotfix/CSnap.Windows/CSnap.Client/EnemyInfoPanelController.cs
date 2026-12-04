using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class EnemyInfoPanelController : APanelController
{
	private MonoEnemyInfoPanelController monoData;

	protected override void OnOpen()
	{
	}

	protected override void OnReset()
	{
		if (Data == null)
		{
			CloseInfoPanel();
			return;
		}
		EnemyDetailsInfoItem component = monoData.transEnemyDetailsInfoItem.GetComponent<EnemyDetailsInfoItem>();
		EnemyDetailParam enemyDetailParam = (EnemyDetailParam)(object)Data;
		component.Refresh(enemyDetailParam.rectTransform, enemyDetailParam.enemyId);
	}

	protected override void OnClose()
	{
		Signals.Get<EnemyUIDetailClose>().Dispatch();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void CloseInfoPanel()
	{
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("EnemyInfoPanelController");
	}

	private void OnBtnCloseClick()
	{
		CloseInfoPanel();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoEnemyInfoPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
