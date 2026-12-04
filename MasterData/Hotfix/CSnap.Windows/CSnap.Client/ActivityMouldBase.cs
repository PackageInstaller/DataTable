using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public abstract class ActivityMouldBase : AUIItemView
{
	protected int _actId;

	protected ModelActivity _modelActivity;

	public string Name;

	public int FuncIndex;

	public void MouldInit()
	{
		BindUI();
		OnMouldInit();
	}

	public void MouldDispose()
	{
		OnMouldDispose();
	}

	protected virtual void OnMouldInit()
	{
	}

	protected virtual void OnMouldDispose()
	{
	}

	private void BindUI()
	{
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
	}

	public void SetActId(int id, int funcIndex = 0)
	{
		BindUI();
		_actId = id;
		FuncIndex = funcIndex;
		__RefreshUI();
	}

	public abstract void __RefreshUI();
}
