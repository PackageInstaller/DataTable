using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(ActorTrack))]
[HideInMenu]
[CustomStyle("Move")]
public class ActorMoveTask : ActorTaskBase
{
	private enum BMLDGMMIEDN
	{
		Serialize,
		RunTime
	}

	public uint[] MovePoints;

	private DCDGFNLILCJ m_command;

	private List<NCNLJOAEJGK> m_GridPoints = new List<NCNLJOAEJGK>();

	private BMLDGMMIEDN m_getPathType;

	public bool MoveDontCover;

	[SerializeField]
	private List<uint> SerializeGridPointsIds;

	public override void GHMPEKMPECH(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA)
	{
		Dictionary<int, List<uint>> dictionary;
		if (!BHNBFNBGGLP.ContainsKey($"MovePath{((ActorTrack)parent).actorID}"))
		{
			dictionary = new Dictionary<int, List<uint>>();
			BHNBFNBGGLP.Add($"MovePath{((ActorTrack)parent).actorID}", dictionary);
		}
		else
		{
			dictionary = (Dictionary<int, List<uint>>)BHNBFNBGGLP.get_Item($"MovePath{((ActorTrack)parent).actorID}");
		}
		List<uint> list = new List<uint>();
		if (!CLFBOGLOFDP())
		{
			foreach (NCNLJOAEJGK gridPoint in m_GridPoints)
			{
				list.Add(gridPoint.GPNEDNDNELJ);
			}
			dictionary.Add(NDAMMHKAGIA, list);
		}
		else
		{
			NKPCJIMOOLG.HCACLDKOOCC("CutScene-Timeline 没有查询到可用的路径 请等待该表演完成后再进行写入");
		}
	}

	private bool CLFBOGLOFDP()
	{
		return m_GridPoints.Count == 0;
	}

	public override void LKAJBCHBCKB()
	{
		SerializeGridPointsIds.Clear();
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		if (m_command.EJDNGDNKGOK())
		{
			IsCompleted = true;
		}
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (IsCompleted)
		{
			return;
		}
		IsCompleted = false;
		if (CLFBOGLOFDP())
		{
			string text = string.Empty;
			uint[] movePoints = MovePoints;
			foreach (uint num in movePoints)
			{
				text += $"Path item : [{num}]";
			}
			NKPCJIMOOLG.HCACLDKOOCC("CutScene-Timeline 人物移动发生意外情况，在处理时路径找不到，尝试再次寻路。路径点：" + text);
			ECFGKHEEFPN(BJNGHCLFJAL);
		}
		m_command = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).FEEJPOONKEC(m_GridPoints, MoveDontCover);
	}

	private void ECFGKHEEFPN(IPMMENMINMA BJNGHCLFJAL, uint DFDMLGBFDCN = 0u)
	{
		if (DFDMLGBFDCN == 0)
		{
			BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).AJNLBAPOCCC(MovePoints, m_GridPoints);
		}
		else
		{
			BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).AJNLBAPOCCC(MovePoints, m_GridPoints, DFDMLGBFDCN);
		}
	}

	public override void GHADIKFOCJJ(IPMMENMINMA BJNGHCLFJAL)
	{
		m_command.CMDIPCEEPHO();
	}

	public override void KODCLKONLGO(Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA)
	{
		if (!BHNBFNBGGLP.ContainsKey($"MovePath{((ActorTrack)parent).actorID}"))
		{
			return;
		}
		Dictionary<int, List<uint>> dictionary = (Dictionary<int, List<uint>>)BHNBFNBGGLP.get_Item($"MovePath{((ActorTrack)parent).actorID}");
		if (!dictionary.ContainsKey(NDAMMHKAGIA))
		{
			return;
		}
		SerializeGridPointsIds.Clear();
		foreach (uint item in dictionary.get_Item(NDAMMHKAGIA))
		{
			SerializeGridPointsIds.Add(item);
		}
	}

	public override void MIOJLKOMEMC(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP)
	{
		if (LKPKEOCIFAI.NFHGNKKDPII.FOIDLODAKPM)
		{
			m_getPathType = BMLDGMMIEDN.Serialize;
		}
		else
		{
			m_getPathType = BMLDGMMIEDN.RunTime;
		}
		switch (m_getPathType)
		{
		case BMLDGMMIEDN.Serialize:
		{
			if (SerializeGridPointsIds.Count > 0)
			{
				m_GridPoints.Clear();
				{
					foreach (uint serializeGridPointsId in SerializeGridPointsIds)
					{
						m_GridPoints.Add(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(serializeGridPointsId));
					}
					break;
				}
			}
			if (BHNBFNBGGLP.TryGetValue(CutsceneInstance.PreGridID, out var value2))
			{
				ECFGKHEEFPN(BJNGHCLFJAL, (uint)value2);
				BHNBFNBGGLP.set_Item(CutsceneInstance.PreGridID, (object)MovePoints[MovePoints.Length - 1]);
			}
			else
			{
				ECFGKHEEFPN(BJNGHCLFJAL);
				BHNBFNBGGLP.Add(CutsceneInstance.PreGridID, MovePoints[MovePoints.Length - 1]);
			}
			break;
		}
		case BMLDGMMIEDN.RunTime:
		{
			if (BHNBFNBGGLP.TryGetValue(CutsceneInstance.PreGridID, out var value))
			{
				ECFGKHEEFPN(BJNGHCLFJAL, (uint)value);
				BHNBFNBGGLP.set_Item(CutsceneInstance.PreGridID, (object)MovePoints[MovePoints.Length - 1]);
			}
			else
			{
				ECFGKHEEFPN(BJNGHCLFJAL);
				BHNBFNBGGLP.Add(CutsceneInstance.PreGridID, MovePoints[MovePoints.Length - 1]);
			}
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
