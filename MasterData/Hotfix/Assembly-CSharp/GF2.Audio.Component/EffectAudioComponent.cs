using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace GF2.Audio.Component;

public class EffectAudioComponent : AudioComponent
{
	[CompilerGenerated]
	private sealed class MLIMOPGPELI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EffectAudioComponent _003C_003E4__this;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xED*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xED*/;
			}
		}

		[DebuggerHidden]
		public MLIMOPGPELI(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			EffectAudioComponent effectAudioComponent = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				CGBMGEDJEOK.GIHGGCIHBLK(effectAudioComponent.ANOCFLLAPBJ.get_Item(_003Ci_003E5__2), effectAudioComponent.gameObject);
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < effectAudioComponent.EHNDALAIHOF.Count)
			{
				_003C_003E2__current = new WaitForSeconds(effectAudioComponent.EHNDALAIHOF.get_Item(_003Ci_003E5__2));
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private bool EOLIMCOHFCK;

	private bool AOOOCFCMBCO;

	private List<float> EHNDALAIHOF = new List<float>();

	private List<int> ANOCFLLAPBJ = new List<int>();

	private string GJPHHLFOJJO = string.Empty;

	private string OOILNHKBHHM = string.Empty;

	private string[] ENBDLCIKANP;

	private string[] GKHEHDJHNKB;

	public Action ExternalPlay;

	[IteratorStateMachine(typeof(MLIMOPGPELI))]
	private IEnumerator CGBOABDPBHI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MLIMOPGPELI(0)
		{
			_003C_003E4__this = this
		};
	}

	[Obsolete("已废弃，需要用SetWeaponSelectorAndTrackByTypeId和SetWeaponPartSelectorAndTrackByTypeId单独设置武器以及枪口配件")]
	public void BJNDLFLLCDF(uint PAPJDGEPNMB)
	{
		MINFKMCIPBJ dataById = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(PAPJDGEPNMB);
		if (dataById != null)
		{
			GJPHHLFOJJO = dataById.JKHGACPNEMP;
			OOILNHKBHHM = dataById.ELNHEKLHDIE;
		}
	}

	private void DDNBCPJIDHG(uint IHCHOJFOAAJ)
	{
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable);
	}

	protected override void OnEnable()
	{
		if (Singleton<OGNDAJIEOHA>.Instance?.MKFKIGOPDGB != null)
		{
			if (DebugSwitcherInBattle)
			{
				PADJHECFOCO();
			}
		}
		else if (PMNHGJLLNKH())
		{
			PADJHECFOCO();
		}
	}

	private void BMFMGKKPNFG(int CONEILLICCH, int JCECOLIPJCB)
	{
		if (CONEILLICCH >= JCECOLIPJCB)
		{
			return;
		}
		float num = EHNDALAIHOF.get_Item(CONEILLICCH);
		int value = ANOCFLLAPBJ.get_Item(CONEILLICCH);
		int i = CONEILLICCH;
		int num2 = JCECOLIPJCB;
		while (i < num2)
		{
			while (i < num2 && EHNDALAIHOF.get_Item(num2) >= num)
			{
				num2--;
			}
			EHNDALAIHOF.set_Item(i, EHNDALAIHOF.get_Item(num2));
			ANOCFLLAPBJ.set_Item(i, ANOCFLLAPBJ.get_Item(num2));
			for (; i < num2 && EHNDALAIHOF.get_Item(i) <= num; i++)
			{
			}
			EHNDALAIHOF.set_Item(num2, EHNDALAIHOF.get_Item(i));
			ANOCFLLAPBJ.set_Item(num2, ANOCFLLAPBJ.get_Item(i));
		}
		EHNDALAIHOF.set_Item(i, num);
		ANOCFLLAPBJ.set_Item(i, value);
		BMFMGKKPNFG(CONEILLICCH, i - 1);
		BMFMGKKPNFG(i + 1, JCECOLIPJCB);
	}

	private void AHJJIEDEOOA()
	{
		BMFMGKKPNFG(0, EHNDALAIHOF.Count - 1);
		for (int num = EHNDALAIHOF.Count - 1; num > 0; num--)
		{
			EHNDALAIHOF.get_Item(num) -= EHNDALAIHOF.get_Item(num - 1);
		}
		StartCoroutine(CGBOABDPBHI());
	}

	public void HDAAILKCNIN(uint[] AADOIIDIOAL)
	{
		if (AADOIIDIOAL != null && AADOIIDIOAL.Length != 0)
		{
			int num = AADOIIDIOAL.Length;
			ENBDLCIKANP = new string[num];
			GKHEHDJHNKB = new string[num];
			for (int i = 0; i < num; i++)
			{
				uint num2 = AADOIIDIOAL[i];
				MINFKMCIPBJ dataById = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(num2, ignoreEmpty: true);
				ENBDLCIKANP[i] = ((dataById == null) ? string.Empty : dataById.JKHGACPNEMP);
				GKHEHDJHNKB[i] = ((dataById == null) ? string.Empty : dataById.ELNHEKLHDIE);
			}
		}
	}

	public void FJCPOAGNAJE(uint OHIMDGMPGPH)
	{
		MINFKMCIPBJ dataById = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(OHIMDGMPGPH, ignoreEmpty: true);
		if (dataById != null)
		{
			GJPHHLFOJJO = dataById.JKHGACPNEMP;
			OOILNHKBHHM = dataById.ELNHEKLHDIE;
		}
	}

	protected override void EHDBFLGLKEE()
	{
		ExternalPlay?.Invoke();
		EHNDALAIHOF.Clear();
		ANOCFLLAPBJ.Clear();
		bool flag = false;
		bool flag2 = Singleton<OGNDAJIEOHA>.Instance?.MKFKIGOPDGB?.PIIILPPHICJ != null;
		BBBBFBEABIE bBBBFBEABIE = BBBBFBEABIE.None;
		if (flag2)
		{
			bBBBFBEABIE = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.PIIILPPHICJ.MOAJPNJBOCC;
		}
		else if (AudioChecker.IMEHFOJFKKB != null)
		{
			bBBBFBEABIE = AudioChecker.IMEHFOJFKKB.cameraStyle;
		}
		PlayOption[] options = Options;
		for (int i = 0; i < options.Length; i++)
		{
			PlayOption playOption = options[i];
			if (!flag2 || ((playOption.ShowStyle & DKDBOKEGBKB.God) != 0 && bBBBFBEABIE == BBBBFBEABIE.God) || ((playOption.ShowStyle & DKDBOKEGBKB.TPS) != 0 && bBBBFBEABIE == BBBBFBEABIE.TPS) || ((playOption.ShowStyle & DKDBOKEGBKB.Any) != 0 && bBBBFBEABIE == BBBBFBEABIE.None))
			{
				if (playOption.delayTime > 0f)
				{
					flag = true;
					EHNDALAIHOF.Add(playOption.delayTime);
					ANOCFLLAPBJ.Add(playOption.AudioId);
				}
				else
				{
					CGBMGEDJEOK.GIHGGCIHBLK(playOption.AudioId, gameObject, GJPHHLFOJJO, OOILNHKBHHM, ENBDLCIKANP, GKHEHDJHNKB);
				}
			}
		}
		if (flag)
		{
			AHJJIEDEOOA();
		}
	}

	public override CBHBABBBDFO OGDHKENHNEN()
	{
		/*Error: Invalid branch target*/;
	}

	public override void OFCHJEBIIKP()
	{
		base.OFCHJEBIIKP();
		StopAllCoroutines();
		PlayOption[] options = Options;
		for (int i = 0; i < options.Length; i++)
		{
			PlayOption playOption = options[i];
			if (playOption.StopOnDisable != FENPJDODHPM.Off)
			{
				PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(playOption.AudioId);
				if (dataById != null)
				{
					CGBMGEDJEOK.MIIEONNGKPC(dataById.OALBLBHCHJH, gameObject);
					DDNBCPJIDHG(dataById.IHCHOJFOAAJ);
				}
			}
		}
	}

	protected override bool PMNHGJLLNKH()
	{
		if (JFIJHGMFIDH.IMEHFOJFKKB != null)
		{
			if (IsPreload)
			{
				IsPreload = false;
				return false;
			}
			return true;
		}
		return false;
	}
}
