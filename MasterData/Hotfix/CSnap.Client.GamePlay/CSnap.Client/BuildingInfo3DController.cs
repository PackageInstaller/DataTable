using CSnap.Core;
using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class BuildingInfo3DController : UI3dScreenController
{
	[SerializeField]
	private TMP_Text txt_name;

	private uint _timerToken;

	public override e3dUIScreenId GetType()
	{
		return e3dUIScreenId.BuildingInfo3DController;
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_timerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerToken);
			_timerToken = 0u;
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
	}

	protected override void OnHide()
	{
		base.OnHide();
	}

	public void DrawView(int lanId, float lifeTime)
	{
		txt_name.text = LocalizationManager.Instance.GetLanguage((ulong)lanId);
		_timerToken = MonoSingleton<TimerManager>.Instance.AddTimer(DelayClose, 1f);
	}

	private void DelayClose()
	{
		_timerToken = 0u;
		MonoSingleton<UI3dViewManager>.Instance.CloseNoEntity3dUI(TokenId);
	}
}
