using Azur.Gameplay.Rogue;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellRogueSkillLine : UIModule
{
	private const string ARC_IMG_LINE = "arcImg_line";

	private const int LINE_WIDTH = 55;

	private LArcImage m_arcImgLine;

	private CellRogueSkillLineOptions m_opts;

	private RogueSkillData m_skillData => AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_arcImgLine = bind.GetComponent<LArcImage>("arcImg_line");
		m_arcImgLine.width = 55f;
	}

	public override void Created()
	{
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

	public void RefreshByData(CellRogueSkillLineOptions opts)
	{
		m_opts = opts;
		RefreshPos();
		RefreshLineState();
	}

	private void RefreshPos()
	{
		RogueSkill skillData = m_skillData.GetSkillData(m_opts.skillLine.skillIdA);
		RogueSkill skillData2 = m_skillData.GetSkillData(m_opts.skillLine.skillIdB);
		if (skillData != null && skillData2 != null)
		{
			if (skillData.cfg.locationx != skillData2.cfg.locationx)
			{
				m_arcImgLine.AddLine(m_opts.skillAPos, m_opts.skillBPos);
			}
			else
			{
				m_arcImgLine.AddLine(m_opts.skillAPos, m_opts.skillBPos, m_opts.centerPos);
			}
			m_arcImgLine.BuildLines();
		}
	}

	public void RefreshLineState()
	{
		switch (m_opts.skillLine.state)
		{
		case ERogueSkillPointLineState.AllActive:
			m_arcImgLine.color = Color.yellow;
			break;
		case ERogueSkillPointLineState.SideCanActive:
			m_arcImgLine.color = Color.green;
			break;
		default:
			m_arcImgLine.color = Color.gray;
			break;
		}
	}
}
