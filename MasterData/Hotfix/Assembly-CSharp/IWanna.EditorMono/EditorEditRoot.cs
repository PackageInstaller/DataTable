using System.Collections.Generic;
using UnityEngine;

namespace IWanna.EditorMono;

public class EditorEditRoot : MonoBehaviour
{
	public Transform TriggerRoot;

	public Transform ActorRoot;

	public Transform PointRoot;

	public Transform StageRoot;

	[SerializeField]
	private GridConfig m_GridConfig = new GridConfig();

	public GridConfig FJBJCINECFC => m_GridConfig;

	public void FJKLFBHGKLD()
	{
		KOGLNLCHMCH.DJOLELDHLPL(TriggerRoot);
		KOGLNLCHMCH.DJOLELDHLPL(ActorRoot);
		KOGLNLCHMCH.DJOLELDHLPL(PointRoot);
		KOGLNLCHMCH.DJOLELDHLPL(StageRoot);
		LHDFNKFPIKP();
	}

	public void DOEAHBKNDEB(uint GICFPAGICGE, string PAAGLONIKFI = "")
	{
		FJKLFBHGKLD();
		FNOAEGPOJKD.ECOMNJFBICL = true;
		PIFEFKIGMGN pIFEFKIGMGN = new PIFEFKIGMGN();
		pIFEFKIGMGN.FLPIEJAFENE = StageRoot;
		pIFEFKIGMGN.IAGBMBEDEGG = ActorRoot;
		pIFEFKIGMGN.LFCNCMBIFOC = PointRoot;
		pIFEFKIGMGN.DJOMCMALKNC = TriggerRoot;
		pIFEFKIGMGN.AAGBDEECPHJ = PAAGLONIKFI;
		GIFHNBFCAPB gIFHNBFCAPB = GIODFHCBMOE.DNDNFPPOBKL(GICFPAGICGE, pIFEFKIGMGN, KAKPGKPKHFL: true);
		JFNBICNDBLF(gIFHNBFCAPB.CEGOMBCLFEM);
	}

	public string GMOBHOILBND()
	{
		return $"OriginX:{m_GridConfig.OriginX},OriginY:{m_GridConfig.OriginY},StageWidth:{m_GridConfig.StageWidth},StageHeight:{m_GridConfig.StageHeight},CellSize:{m_GridConfig.CellSize},End:End";
	}

	private void LHDFNKFPIKP()
	{
		m_GridConfig.CellSize = 0.96f;
		m_GridConfig.StageWidth = 19.2f;
		m_GridConfig.StageHeight = 10.8f;
		m_GridConfig.OriginX = 0f;
		m_GridConfig.OriginY = 0f;
	}

	public void JFNBICNDBLF(IDictionary<string, string> DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			if (DMLAAAJAFLL.TryGetValue("OriginX", out var value))
			{
				m_GridConfig.OriginX = float.Parse(value);
			}
			else
			{
				m_GridConfig.OriginX = 0f;
			}
			if (DMLAAAJAFLL.TryGetValue("OriginY", out var value2))
			{
				m_GridConfig.OriginY = float.Parse(value2);
			}
			else
			{
				m_GridConfig.OriginY = 0f;
			}
			if (DMLAAAJAFLL.TryGetValue("StageWidth", out var value3))
			{
				m_GridConfig.StageWidth = float.Parse(value3);
			}
			if (DMLAAAJAFLL.TryGetValue("StageHeight", out var value4))
			{
				m_GridConfig.StageHeight = float.Parse(value4);
			}
			if (DMLAAAJAFLL.TryGetValue("CellSize", out var value5))
			{
				m_GridConfig.CellSize = float.Parse(value5);
			}
		}
	}
}
