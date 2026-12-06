using UnityEngine;

public class BlockUnitCtrl : BaseUnitCtrl
{
	public BlockUnitView blockView { get; set; }

	public BlockUnitModel blockModel { get; set; }

	public void Init(Transform parent, BlockUnitModel model)
	{
		if (!_inited)
		{
			_inited = true;
			_selectGrids = MapCtrl.inst.selectGrids;
			Common.Assert(parent != null);
			transform.SetParent(parent);
			base.model = model;
			blockModel = model;
			blockView = base.gameObject.RequireHotComponent<BlockUnitView>();
			blockView.Init(this, model);
			view = blockView;
			GameObject gameObject = base.gameObject;
			string name = gameObject.name;
			gameObject.name = name + "_" + model.ModelName + "_" + model.Name + "_" + model.dynamicId;
			BuffContainer = new BaseBuffContainer();
			_currentAI = BaseAI.GetAI(model.aiType, this);
			_originAI = _currentAI;
			_tipCtrl = base.gameObject.AddHotComponent<BFTipDisplayCtrl>();
			_tipCtrl.Init(transform, view);
		}
	}

	public override void InitOnStartBattle(PerformData performData)
	{
	}
}
