using Cysharp.Text;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRaisingActorAttributeTrainResult : CellRaisingActorAttribute
{
	protected const string TXT_TRAIN = "txt_train";

	protected const string ACTIVE_ADD = "active_add";

	protected const string GO_ADDITION = "go_addition";

	protected const string VX_SELECTION = "vx_selection";

	protected const string VX_SELECTION_FILLED = "vx_selection_filled";

	protected const string GO_NOMAL = "go_nomal";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTrain;

	protected GameObjectBinderWrapBool m_activeAdd;

	protected GameObjectBinderWrapBool m_goAddition;

	protected GameObjectBinderWrapBool m_vxSelection;

	protected GameObjectBinderWrapBool m_vxSelectionFilled;

	protected GameObjectBinderWrapBool m_goNomal;

	protected override string LevelIconPath => "ScenarioIcon/tex_cul{0}_common_word_1{1}";

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTrain = new LTextMeshProUGUIBinderWrap<string>("txt_train", bind);
		m_activeAdd = new GameObjectBinderWrapBool("active_add", bind);
		m_goAddition = new GameObjectBinderWrapBool("go_addition", bind);
		m_vxSelection = new GameObjectBinderWrapBool("vx_selection", bind);
		m_vxSelectionFilled = new GameObjectBinderWrapBool("vx_selection_filled", bind);
		if (bind.Get<GameObject>("go_nomal") != null)
		{
			m_goNomal = new GameObjectBinderWrapBool("go_nomal", bind);
		}
	}

	public override void SetAddValue(int value)
	{
		base.SetAddValue(value);
		m_vxSelection.Value = false;
		m_vxSelectionFilled.Value = false;
		if (value > 0)
		{
			m_vxSelection.Value = true;
			m_vxSelectionFilled.Value = true;
			if (m_goNomal.bindData.obj != null)
			{
				m_goNomal.Value = false;
			}
			m_goAddition.Value = true;
			m_activeAdd.Value = true;
			m_txtTrain.Value = ZString.Concat("+", value);
		}
		else
		{
			if (m_goNomal.bindData.obj != null)
			{
				m_goNomal.Value = true;
			}
			m_goAddition.Value = false;
			m_activeAdd.Value = false;
			m_txtTrain.Value = string.Empty;
		}
	}
}
