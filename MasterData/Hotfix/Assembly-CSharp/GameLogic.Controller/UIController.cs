using Framework.Helper;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Controller;

public abstract class UIController<TModel> : ControlBase where TModel : IDataModel
{
	private TModel _model;

	protected TModel Model => _model;

	public override void ResetModel()
	{
		_model = Singleton<DataModelManager>.Get().GetModel<TModel>();
		ref TModel reference = ref _model;
		TModel val = default;
		if (val == null)
		{
			val = reference;
			reference = ref val;
			if (val == null)
			{
				return;
			}
		}
		reference.Reset();
	}

	protected override void BindModel()
	{
		_model = Singleton<DataModelManager>.Get().GetModel<TModel>();
	}

	protected override void DisposeModel()
	{
		Singleton<DataModelManager>.Get().RemoveModel<TModel>();
	}

	protected TModel GetBindModel()
	{
		return _model;
	}
}
