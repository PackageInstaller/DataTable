using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.World.Interact;

public class HandmadeInteractBinding : MonoBehaviour, IHHBMCADHEK
{
	public EHHOIKPPCHM _handmadeItemData;

	public uint _interactType;

	public GPEKGKGNCMH _lobbyHandmadeInteractTip;

	private void OnDestroy()
	{
		if (_lobbyHandmadeInteractTip != null)
		{
			_lobbyHandmadeInteractTip.BGEOHDGJPOC();
		}
	}

	public uint IJGFCLHOGPL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void BLPDIPMOJAA()
	{
	}

	public bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, _interactType)
		};
	}

	public void EKAIALCAEOO()
	{
		if (_lobbyHandmadeInteractTip != null)
		{
			_lobbyHandmadeInteractTip.BGEOHDGJPOC();
		}
		_lobbyHandmadeInteractTip = new GPEKGKGNCMH();
		_lobbyHandmadeInteractTip.LPGHBBNLIFA(this);
		IDLGIOCPGGO(JMIBAFKJDJF: true);
	}

	public void Update()
	{
		if (_lobbyHandmadeInteractTip != null)
		{
			_lobbyHandmadeInteractTip.Update();
		}
	}

	public void DMHKKDLPIBK()
	{
	}

	public bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
	}

	public void IDLGIOCPGGO(bool JMIBAFKJDJF)
	{
		if (_lobbyHandmadeInteractTip != null)
		{
			_lobbyHandmadeInteractTip.PHGOAMJKHEP(JMIBAFKJDJF);
		}
	}

	public uint ECPJNEDJIEA()
	{
		return _handmadeItemData.OEEJMMKLOLE;
	}

	public HandmadeInteractBinding()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PKBKGFGNFBL(EHHOIKPPCHM OEDJAIAEONJ)
	{
		_handmadeItemData = OEDJAIAEONJ;
		if (_handmadeItemData != null)
		{
			_interactType = _handmadeItemData.JDCOBDCNKLP.JDPLBAMGNAN;
			EKAIALCAEOO();
		}
	}

	public GameObject GCOOLHFBGDC()
	{
		/*Error: Read out of bounds.*/;
	}

	public bool BGEKJGFPAPK()
	{
		return BNBIEELLEML.BGEKJGFPAPK(gameObject, 2f);
	}

	public void PJGMCHGLMAD()
	{
		uint interactType = _interactType;
		if (interactType == 802)
		{
			PBJIOMMEIAL.HMLMGCIFDLL lCHDHKPOFMB = new PBJIOMMEIAL.HMLMGCIFDLL
			{
				IDJCBOFLHHL = _handmadeItemData
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILetterDialog, lCHDHKPOFMB);
			FFOKLPLMDBJ fFOKLPLMDBJ = Singleton<ELCLECKEIGP>.Instance.JFHGOCOJJEB(_handmadeItemData.OEEJMMKLOLE);
			if (fFOKLPLMDBJ != null)
			{
				Singleton<ONBHCLCNKEA>.Instance.KMMCGJNPEGP(_handmadeItemData.OEEJMMKLOLE, _handmadeItemData.LFBGHOFDFDO.OMPKIALFHKL, fFOKLPLMDBJ.HGDCIDANMCL, fFOKLPLMDBJ.IDCDOBMGOKG);
			}
		}
	}
}
