using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

public sealed class DarKovClothRig : MonoBehaviour
{
	[Serializable]
	public sealed class ChainEntry
	{
		public OHPOMAHOBMK group;

		public Transform chainRoot;

		public DynamicBone bone;

		public AnimationCurve nodeRadius = new AnimationCurve();
	}

	private const float OJONFMBBAEH = 0.2f;

	private const int BFAJILANAPH = 4;

	[SerializeField]
	private DarKovClothProfile _profile;

	[SerializeField]
	private DarKovClothCharacterProfile _characterProfile;

	[SerializeField]
	private List<ChainEntry> _chains = new List<ChainEntry>();

	[SerializeField]
	private List<DynamicBoneCollider> _colliders = new List<DynamicBoneCollider>();

	private readonly int[] GMHPJPOCEGC = new int[4];

	private readonly int[] EACODODDHJK = new int[4];

	private readonly float[] GCMODHBFDDM = new float[4];

	private readonly float[] IHHLFEFLNHK = new float[4];

	private bool FPODNFBGGAO;

	public DarKovClothProfile AHHEGJHDLCE
	{
		get
		{
			return _profile;
		}
		set
		{
			_profile = value;
		}
	}

	public DarKovClothCharacterProfile BFKFOFJIIFK
	{
		get
		{
			return _characterProfile;
		}
		set
		{
			_characterProfile = value;
		}
	}

	public List<ChainEntry> OKPFMIPAMCB => _chains;

	public List<DynamicBoneCollider> HCGOICAFHMJ => _colliders;

	public void JJCAICPEMFB()
	{
		for (int i = 0; i < 4; i++)
		{
			GMHPJPOCEGC[i] = 0;
			EACODODDHJK[i] = 0;
			GCMODHBFDDM[i] = 1f;
			IHHLFEFLNHK[i] = 1f;
			PHHDGOGMELA(i, BMOHPPJLGFH: true);
			NEHNNAMOANG(i, 1f);
		}
		FPODNFBGGAO = false;
	}

	public DarKovClothProfile.GroupTemplate AKDLNNMEGBO(OHPOMAHOBMK NLNIODAMACF)
	{
		DarKovClothProfile.GroupTemplate groupTemplate = ((_characterProfile != null) ? _characterProfile.AKDLNNMEGBO(NLNIODAMACF) : null);
		if (groupTemplate == null && !(_profile == null))
		{
			return _profile.AKDLNNMEGBO(NLNIODAMACF);
		}
		return groupTemplate;
	}

	public void HANIMDNOHOI(CLAECFKKBHO IMJEPJKHLDA)
	{
		for (int i = 0; i < 4; i++)
		{
			GMHPJPOCEGC[i] &= (int)(~IMJEPJKHLDA);
			EACODODDHJK[i] &= (int)(~IMJEPJKHLDA);
			DIBMJAGHDGD(i);
		}
	}

	public void ADELMNBLPMK(OHPOMAHOBMK NLNIODAMACF, DynamicBone JDHGKBKLNCB)
	{
		DarKovClothProfile.ADELMNBLPMK(AKDLNNMEGBO(NLNIODAMACF), JDHGKBKLNCB);
	}

	public void IFMBIMJLNIH(OHPOMAHOBMK NLNIODAMACF, CLAECFKKBHO IMJEPJKHLDA)
	{
		if (NLNIODAMACF >= OHPOMAHOBMK.Hem && NLNIODAMACF < (OHPOMAHOBMK)4)
		{
			GMHPJPOCEGC[(int)NLNIODAMACF] &= (int)(~IMJEPJKHLDA);
			EACODODDHJK[(int)NLNIODAMACF] &= (int)(~IMJEPJKHLDA);
			DIBMJAGHDGD((int)NLNIODAMACF);
		}
	}

	private void Update()
	{
		if (!FPODNFBGGAO)
		{
			return;
		}
		bool fPODNFBGGAO = false;
		float maxDelta = Time.deltaTime / 0.2f;
		for (int i = 0; i < 4; i++)
		{
			if (!Mathf.Approximately(GCMODHBFDDM[i], IHHLFEFLNHK[i]))
			{
				GCMODHBFDDM[i] = Mathf.MoveTowards(GCMODHBFDDM[i], IHHLFEFLNHK[i], maxDelta);
				NEHNNAMOANG(i, GCMODHBFDDM[i]);
				if (!Mathf.Approximately(GCMODHBFDDM[i], IHHLFEFLNHK[i]))
				{
					fPODNFBGGAO = true;
				}
			}
		}
		FPODNFBGGAO = fPODNFBGGAO;
	}

	private void DIBMJAGHDGD(int DJEPAGCGMAC)
	{
		if (GMHPJPOCEGC[DJEPAGCGMAC] != 0)
		{
			PHHDGOGMELA(DJEPAGCGMAC, BMOHPPJLGFH: false);
			return;
		}
		PHHDGOGMELA(DJEPAGCGMAC, BMOHPPJLGFH: true);
		float num = ((EACODODDHJK[DJEPAGCGMAC] != 0) ? 0f : 1f);
		if (!Mathf.Approximately(num, IHHLFEFLNHK[DJEPAGCGMAC]))
		{
			IHHLFEFLNHK[DJEPAGCGMAC] = num;
			FPODNFBGGAO = true;
		}
	}

	public static void LFEKAHBBOLH(ChainEntry AKOPIEPIMGE)
	{
		if (AKOPIEPIMGE != null && !(AKOPIEPIMGE.bone == null) && AKOPIEPIMGE.nodeRadius != null && AKOPIEPIMGE.nodeRadius.length != 0)
		{
			AKOPIEPIMGE.bone.m_Radius = 1f;
			AKOPIEPIMGE.bone.m_RadiusDistrib = AKOPIEPIMGE.nodeRadius;
		}
	}

	public void KCBNOOECHGM()
	{
		if (_profile == null && _characterProfile == null)
		{
			return;
		}
		for (int i = 0; i < _chains.Count; i++)
		{
			ChainEntry chainEntry = _chains.get_Item(i);
			if (!(chainEntry.bone == null))
			{
				ADELMNBLPMK(chainEntry.group, chainEntry.bone);
				LFEKAHBBOLH(chainEntry);
				if (Application.isPlaying)
				{
					chainEntry.bone.DBBKBKDBBFA();
				}
			}
		}
	}

	public void EJIPGILNJEP(CLAECFKKBHO IMJEPJKHLDA, bool EGJMJPGDGIL = false)
	{
		for (int i = 0; i < 4; i++)
		{
			if (EGJMJPGDGIL)
			{
				GMHPJPOCEGC[i] |= (int)IMJEPJKHLDA;
			}
			else
			{
				EACODODDHJK[i] |= (int)IMJEPJKHLDA;
			}
			DIBMJAGHDGD(i);
		}
	}

	private void NEHNNAMOANG(int DJEPAGCGMAC, float HKBKMKOIBMD)
	{
		for (int i = 0; i < _chains.Count; i++)
		{
			ChainEntry chainEntry = _chains.get_Item(i);
			if (chainEntry.group == (OHPOMAHOBMK)DJEPAGCGMAC)
			{
				DynamicBone bone = chainEntry.bone;
				if (bone != null && bone.enabled)
				{
					bone.FMIFFBLGHPL(HKBKMKOIBMD);
				}
			}
		}
	}

	private void OnEnable()
	{
		JJCAICPEMFB();
		KCBNOOECHGM();
	}

	private void PHHDGOGMELA(int DJEPAGCGMAC, bool BMOHPPJLGFH)
	{
		for (int i = 0; i < _chains.Count; i++)
		{
			ChainEntry chainEntry = _chains.get_Item(i);
			if (chainEntry.group != (OHPOMAHOBMK)DJEPAGCGMAC)
			{
				continue;
			}
			DynamicBone bone = chainEntry.bone;
			if (bone != null && bone.enabled != BMOHPPJLGFH)
			{
				bone.enabled = BMOHPPJLGFH;
				if (BMOHPPJLGFH)
				{
					GCMODHBFDDM[DJEPAGCGMAC] = IHHLFEFLNHK[DJEPAGCGMAC];
					bone.FMIFFBLGHPL(GCMODHBFDDM[DJEPAGCGMAC]);
				}
			}
		}
	}

	public void GGBNOAJNHDF(OHPOMAHOBMK NLNIODAMACF, CLAECFKKBHO IMJEPJKHLDA, bool EGJMJPGDGIL = false)
	{
		if (NLNIODAMACF >= OHPOMAHOBMK.Hem && NLNIODAMACF < (OHPOMAHOBMK)4)
		{
			if (EGJMJPGDGIL)
			{
				GMHPJPOCEGC[(int)NLNIODAMACF] |= (int)IMJEPJKHLDA;
			}
			else
			{
				EACODODDHJK[(int)NLNIODAMACF] |= (int)IMJEPJKHLDA;
			}
			DIBMJAGHDGD((int)NLNIODAMACF);
		}
	}
}
