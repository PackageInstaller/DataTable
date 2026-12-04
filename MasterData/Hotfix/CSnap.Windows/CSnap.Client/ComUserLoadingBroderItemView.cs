using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class ComUserLoadingBroderItemView : AUIItemView
{
	[SerializeField]
	public Transform transLoadingBorder;

	private int _loadingBorderId;

	private LobbyUserDecorationInfo _loadingBorderInfo;

	protected override void OnOpen()
	{
		base.OnOpen();
		Refresh();
	}

	protected override void OnClose()
	{
		base.OnClose();
		RecycleDecoration();
	}

	private void RecycleDecoration()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_loadingBorderInfo);
		_loadingBorderInfo = default;
	}

	private void Refresh()
	{
		RecycleDecoration();
		if (_loadingBorderId != 0)
		{
			_loadingBorderInfo = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(_loadingBorderId, transLoadingBorder, Vector3.zero, Vector3.zero, Vector3.one);
		}
	}

	public void Refresh(int loadingBorderId)
	{
		if (loadingBorderId != _loadingBorderId)
		{
			_loadingBorderId = loadingBorderId;
			Refresh();
		}
	}
}
