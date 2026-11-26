using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellNestPetIcon : UIModule
{
	private LImage m_ImgPetIcon;

	private LImage m_ImgElementIcon;

	private LTextMeshProUGUI m_TxtPetLv;

	private LToggle m_toggleContent;

	private LImage m_ImgPetIconCircle;

	private readonly Dictionary<int, string> m_PosToTimerNameMap = new Dictionary<int, string>
	{
		{ 0, "#afbaff" },
		{ 1, "#ff9f6f" },
		{ 2, "#65ddba" }
	};

	public override void Created()
	{
		InitStaticUI();
	}

	public override void OnOpen()
	{
	}

	public override void Destroy()
	{
		ClearStaticUI();
	}

	private void InitStaticUI()
	{
		m_ImgPetIcon = bind.GetComponent<LImage>("img_icon");
		m_ImgElementIcon = bind.GetComponent<LImage>("img_iconEle");
		m_TxtPetLv = bind.GetComponent<LTextMeshProUGUI>("txt_lv");
		m_toggleContent = bind.GetComponent<LToggle>("toggle_show");
		m_ImgPetIconCircle = bind.GetComponent<LImage>("img_cicle");
		if (m_ImgPetIcon == null)
		{
			MJLog.LogError("CellNestPetIcon: m_ImgPetIcon is null");
		}
		if (m_ImgElementIcon == null)
		{
			MJLog.LogError("CellNestPetIcon: m_ImgElementIcon is null");
		}
		if (m_TxtPetLv == null)
		{
			MJLog.LogError("CellNestPetIcon: m_TxtPetLv is null");
		}
		if (m_toggleContent == null)
		{
			MJLog.LogError("CellNestPetIcon: m_toggleContent is null");
		}
		if (m_ImgPetIconCircle == null)
		{
			MJLog.LogError("CellNestPetIcon: m_ImgPetIconCircle is null");
		}
	}

	private void ClearStaticUI()
	{
		m_ImgPetIcon = null;
		m_ImgElementIcon = null;
		m_TxtPetLv = null;
		m_toggleContent = null;
	}

	public void Refresh(int petGuid)
	{
		LuaTable luaTable = LuaShitManager.L_PetStore.DoFunc<int, LuaTable>("getPetItem", petGuid);
		if (luaTable == null)
		{
			return;
		}
		int num = luaTable.Get<int>("lv");
		m_TxtPetLv.text = "Lv." + num;
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(luaTable.DoFunc<int>("petCfgId"));
		if (!(data == null))
		{
			m_ImgPetIcon.LoadSprite(data.petIcon[0]);
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(data.element.get_Item(0));
			if (!(data2 == null) && data2.skillElem.Length != 0)
			{
				m_ImgElementIcon.LoadSprite(data2.skillElem[0]);
			}
		}
	}

	public void RefreshNew(int petCgfId, int petLevel, int Pos, int petSpecial)
	{
		m_toggleContent.isOn = true;
		m_TxtPetLv.text = "Lv." + petLevel;
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petCgfId);
		if (data == null)
		{
			m_toggleContent.isOn = false;
			return;
		}
		if (petSpecial == 1 || petSpecial == 3 || petSpecial == 4)
		{
			m_ImgPetIcon.LoadSprite(data.GetPetIcon(1));
		}
		else
		{
			m_ImgPetIcon.LoadSprite(data.GetPetIcon());
		}
		TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(data.element.get_Item(0));
		if (!(data2 == null) && data2.skillElem.Length != 0)
		{
			m_ImgElementIcon.LoadSprite(data2.skillElem[0]);
			ColorUtility.TryParseHtmlString(m_PosToTimerNameMap.get_Item(Pos), out var color);
			m_ImgPetIconCircle.color = color;
		}
	}
}
