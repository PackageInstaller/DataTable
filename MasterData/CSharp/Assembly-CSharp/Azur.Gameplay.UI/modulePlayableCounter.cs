using Lens.Framework.UI;

namespace Azur.Gameplay.UI;

public class modulePlayableCounter : UIModule
{
	protected const string ITEM_REMAIN_TEXT_CONTROLLER = "itemRemainTextController";

	protected const string TEXT_KIBO = "text_kibo";

	protected ComboTextController m_itemRemainTextController;

	protected LTextMeshProUGUI m_textKibo;

	public override void BindComponent()
	{
		base.BindComponent();
		m_itemRemainTextController = bind.GetComponent<ComboTextController>("itemRemainTextController");
		m_textKibo = bind.GetComponent<LTextMeshProUGUI>("text_kibo");
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
	}

	public override void Created()
	{
	}

	public void Init(int number, string opTipKey)
	{
		m_itemRemainTextController.Init(number);
		m_textKibo.text = opTipKey;
	}

	public void SetNumber(int number)
	{
		m_itemRemainTextController.SetNumber(number);
	}
}
