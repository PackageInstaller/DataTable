using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_FormationSoulCell : UIBaseNode
{
	public enum ShowMode
	{
		Type3D,
		Type2D
	}

	protected class UIB_UIN_FormationSoulCell
	{
		public GameObject replace { get; protected set; }

		public GameObject model2DRoot { get; protected set; }

		public GameObject model3DRoot { get; protected set; }

		public ExButton btnPopup { get; protected set; }

		public GrayGroup grayGroup { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("replace", out var value);
			replace = value;
			__binding.TryGetVariableValue<GameObject>("model2DRoot", out var value2);
			model2DRoot = value2;
			__binding.TryGetVariableValue<GameObject>("model3DRoot", out var value3);
			model3DRoot = value3;
			__binding.TryGetVariableValue<ExButton>("btnPopup", out var value4);
			btnPopup = value4;
			__binding.TryGetVariableValue<GrayGroup>("grayGroup", out var value5);
			grayGroup = value5;
		}
	}

	private FormationHeroData posHereData;

	private HeroData _heroData;

	private ShowMode _showMode;

	private UIEntityViewHelper _entityHelper;

	private UIN_FormationCellDetail _view2D;

	private UIN_FormationCellDetail _view3D;

	public HeroData heroData => _heroData;

	protected UIB_UIN_FormationSoulCell ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_FormationSoulCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_view2D = InitChildNode<UIN_FormationCellDetail>(ui.model2DRoot);
		_view3D = InitChildNode<UIN_FormationCellDetail>(ui.model3DRoot);
		ui.replace.SetActive(value: false);
	}

	protected override void OnShow()
	{
		_entityHelper = UIEntityViewHelper.NewFromPool();
	}

	protected override void OnHide()
	{
		_heroData = null;
		ClearModel();
	}

	protected override void AddUGUIListener()
	{
		ui.btnPopup.AddClickEvent(OnClickBtnPopup);
	}

	protected override void OnDispose()
	{
	}

	public void Show(FormationHeroData data, ShowMode showMode, int index)
	{
		Show();
		_showMode = showMode;
		posHereData = data;
		_heroData = data.heroData;
		ui.replace.SetActive(!data.isRegularHeroPos);
		if (_showMode == ShowMode.Type2D)
		{
			_view2D.Show(_heroData, ShowMode.Type2D, null);
			_view3D.Hide();
		}
		else
		{
			_view3D.Show(_heroData, ShowMode.Type3D, _entityHelper);
			_view2D.Hide();
		}
		if (_heroData == null)
		{
			ClearModel();
		}
		gameObject.name = "FormationSoulCell_" + (index + 1);
	}

	private void ClearModel()
	{
		if (_entityHelper != null)
		{
			_entityHelper?.Put2Pool();
			_entityHelper = null;
		}
	}

	private void OnClickBtnPopup()
	{
		OpenUI<UIFormationPopup>(UD_FormationPopup.Create(posHereData));
	}

	public void SetGray(bool value)
	{
		ui.grayGroup.isGray = value;
	}
}
