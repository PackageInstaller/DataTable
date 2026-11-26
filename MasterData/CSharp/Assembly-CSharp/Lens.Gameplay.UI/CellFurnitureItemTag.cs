using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellFurnitureItemTag : UIModule
{
	private const string IMG_INTERACT = "imgInteract";

	private const string TXT_INTERACT = "txtInteract";

	private LImageBinderWrap<string> m_imgInteract;

	private LTextMeshProUGUIBinderWrap<string> m_txtInteract;

	private readonly Dictionary<FurnitureItemInteractType, string> interacWordsTable = new Dictionary<FurnitureItemInteractType, string>
	{
		{
			FurnitureItemInteractType.None,
			"ui_homefurniture_shop_type_03"
		},
		{
			FurnitureItemInteractType.Single,
			"ui_homefurniture_shop_type_02"
		},
		{
			FurnitureItemInteractType.Double,
			"ui_homefurniture_shop_type_01"
		}
	};

	private readonly Dictionary<FurnitureItemInteractType, string> interacIconTable = new Dictionary<FurnitureItemInteractType, string>
	{
		{
			FurnitureItemInteractType.None,
			"HomeFurnitureShop/tex_home_furniture_shop_icon_exchange_03.png"
		},
		{
			FurnitureItemInteractType.Single,
			"HomeFurnitureShop/tex_home_furniture_shop_icon_exchange_02.png"
		},
		{
			FurnitureItemInteractType.Double,
			"HomeFurnitureShop/tex_home_furniture_shop_icon_exchange_01.png"
		}
	};

	private int m_interactType = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgInteract = new LImageBinderWrap<string>("imgInteract", bind);
		m_txtInteract = new LTextMeshProUGUIBinderWrap<string>("txtInteract", bind);
	}

	public override void Created()
	{
	}

	private void Refresh()
	{
		SetInteractUI(m_interactType);
	}

	public void SetInteractUI(int interactType)
	{
		if (interactType >= 0 && bind != null)
		{
			if (interacWordsTable.TryGetValue((FurnitureItemInteractType)interactType, out var value))
			{
				m_txtInteract.Value = TDWordsTable.GetValue(value);
			}
			if (interacIconTable.TryGetValue((FurnitureItemInteractType)interactType, out var value2))
			{
				m_imgInteract.Value = value2;
			}
		}
	}

	public void SetInteractType(int interactType)
	{
		m_interactType = interactType;
		Refresh();
	}

	public void SetCustomType(string tag, string tagIcon)
	{
		m_txtInteract.Value = tag;
		m_imgInteract.Value = tagIcon;
	}

	public override void OnClose()
	{
		base.OnClose();
	}
}
