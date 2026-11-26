using Azur.Gameplay.Table;

namespace Azur.Gameplay.UI;

public class CellDragonSimple : UIModule
{
	private const string IMG_SKILL = "img_skill";

	private LImageBinderWrap<string> m_imgSkill;

	private int m_dragonId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgSkill = new LImageBinderWrap<string>("img_skill", bind);
	}

	public override void Created()
	{
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitUIEvents()
	{
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is CellDragonSimpleOptions cellDragonSimpleOptions)
		{
			m_dragonId = cellDragonSimpleOptions.dragonId;
		}
	}

	public void RefreshUI()
	{
		if (m_dragonId != 0)
		{
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_dragonId);
			if (!(data == default(TDRogueDragon)))
			{
				m_imgSkill.Value = data.GetIcon(0);
			}
		}
	}
}
