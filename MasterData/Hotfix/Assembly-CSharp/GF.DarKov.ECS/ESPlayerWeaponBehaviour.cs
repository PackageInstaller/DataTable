using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;

namespace GF.DarKov.ECS;

[Serializable]
public class ESPlayerWeaponBehaviour : PlayableBehaviour
{
	[CompilerGenerated]
	private sealed class PHNHNLNPIII
	{
		public ESPlayerWeaponBehaviour _003C_003E4__this;

		public JFIFDPGICMO weaponVH;

		internal void IIBPFOFNNPE(bool success)
		{
			if (!_003C_003E4__this._restored && _003C_003E4__this._temporaryWeaponVH == weaponVH)
			{
				if (success && _003C_003E4__this.AKFGHJGMHHL())
				{
					weaponVH.FPNPPHIPMGF(HAMJCPFIONN: true);
					return;
				}
				Debug.LogWarning($"[DarKovSkill] Temporary weapon mesh unavailable, weaponId={_003C_003E4__this.WeaponId}");
				_003C_003E4__this.MJLCFIFECPN();
			}
		}

		public PHNHNLNPIII()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint WeaponId;

	private NOIBENINIII _target;

	private KLEJAKJNEKA _targetView;

	private GameObject _characterObject;

	private HLFJFFGAHIC _originalWeaponVH;

	private GameObject _originalWeaponObject;

	private bool _originalWeaponLoaded;

	private JFIFDPGICMO _temporaryWeaponVH;

	private IDisposable _hideHandle;

	private bool _restored;

	private async Task KPBMIKECGNI(JFIFDPGICMO JLKJKILKOAF, MBOJDGNMEIC OEOKDLCHBEC)
	{
		PHNHNLNPIII CS_0024_003C_003E8__locals13 = new PHNHNLNPIII();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.weaponVH = JLKJKILKOAF;
		try
		{
			bool loaded = await CS_0024_003C_003E8__locals13.weaponVH.CBBBACEDFIK();
			while (!_restored && AKFGHJGMHHL() && (_originalWeaponVH?.CEGLHPJPGDC ?? false))
			{
				await Task.Yield();
			}
			if (_restored || _temporaryWeaponVH != CS_0024_003C_003E8__locals13.weaponVH)
			{
				return;
			}
			if (!loaded || !AKFGHJGMHHL() || !CS_0024_003C_003E8__locals13.weaponVH.MPLBMOBPADA(out var BPNAMLNEDMJ))
			{
				Debug.LogWarning($"[DarKovSkill] Temporary weapon model unavailable, weaponId={WeaponId}");
				MJLCFIFECPN();
				return;
			}
			if (_originalWeaponVH != null)
			{
				_originalWeaponLoaded = _originalWeaponVH.MPLBMOBPADA(out _originalWeaponObject);
			}
			if (OEOKDLCHBEC.HGMCBKNLAEM != null)
			{
				WeaponAssembler component = BPNAMLNEDMJ.GetComponent<WeaponAssembler>();
				if (component == null)
				{
					throw new InvalidOperationException("Temporary weapon model has no WeaponAssembler.");
				}
				component.EMLMAJEFOJL(OEOKDLCHBEC.HGMCBKNLAEM);
			}
			if (!CS_0024_003C_003E8__locals13.weaponVH.MCFCIMDABED(_characterObject, (bool success) =>
			{
				if (!CS_0024_003C_003E8__locals13._003C_003E4__this._restored && CS_0024_003C_003E8__locals13._003C_003E4__this._temporaryWeaponVH == CS_0024_003C_003E8__locals13.weaponVH)
				{
					if (success && CS_0024_003C_003E8__locals13._003C_003E4__this.AKFGHJGMHHL())
					{
						CS_0024_003C_003E8__locals13.weaponVH.FPNPPHIPMGF(HAMJCPFIONN: true);
					}
					else
					{
						Debug.LogWarning($"[DarKovSkill] Temporary weapon mesh unavailable, weaponId={CS_0024_003C_003E8__locals13._003C_003E4__this.WeaponId}");
						CS_0024_003C_003E8__locals13._003C_003E4__this.MJLCFIFECPN();
					}
				}
			}))
			{
				Debug.LogWarning($"[DarKovSkill] Temporary weapon binding failed, weaponId={WeaponId}");
				MJLCFIFECPN();
			}
		}
		catch (Exception arg)
		{
			Debug.LogError($"[DarKovSkill] Temporary weapon model failed, weaponId={WeaponId}, error={arg}");
			MJLCFIFECPN();
		}
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
		((IntPtr[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (IntPtr)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MJLCFIFECPN()
	{
		if (_restored)
		{
			return;
		}
		_restored = true;
		try
		{
			_temporaryWeaponVH?.ACOFDDBLBMI();
		}
		finally
		{
			_hideHandle?.Dispose();
			_hideHandle = null;
			_temporaryWeaponVH = null;
			_originalWeaponVH = null;
			_originalWeaponObject = null;
			_originalWeaponLoaded = false;
			_characterObject = null;
			_targetView = null;
			_target = null;
		}
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
		((IntPtr[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (IntPtr)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void OnGraphStart(Playable GJIMKFDJNAL)
	{
		if (WeaponId == 0)
		{
			return;
		}
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null || nOIBENINIII.PCEENLDJAOB || nOIBENINIII.HBGBMHBDPGK == null || nOIBENINIII.KDNGOJBGBPC == null || nOIBENINIII.DIMLPEDMIBI == null || !nOIBENINIII.DIMLPEDMIBI.MPLBMOBPADA(out var BPNAMLNEDMJ) || BPNAMLNEDMJ == null)
		{
			return;
		}
		AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(WeaponId, ignoreEmpty: true);
		if (dataById == null)
		{
			Debug.LogWarning($"[DarKovSkill] Weapon model config not found, weaponId={WeaponId}");
			return;
		}
		MBOJDGNMEIC mBOJDGNMEIC = new MBOJDGNMEIC(dataById.BJHIGAPDGBP);
		if (string.IsNullOrEmpty(dataById.JOKHGFMKLHL))
		{
			EJNIMGOPKGL eJNIMGOPKGL = MHJIIPMGNOD.IJPDNGCJAKA(dataById.BJHIGAPDGBP, GCKPICGHAPN: true);
			if (eJNIMGOPKGL != null)
			{
				mBOJDGNMEIC.IBCBOAOGLLO(new HGMCBKNLAEM(eJNIMGOPKGL.BJHIGAPDGBP));
			}
			mBOJDGNMEIC.HGMCBKNLAEM.BJBBGOFLBJE = MHJIIPMGNOD.EKKGGPFIOBK(WeaponId, 0u);
			mBOJDGNMEIC.HGMCBKNLAEM.OLEDCHBCNBE = mBOJDGNMEIC.HGMCBKNLAEM.JKCGCFFHCAE != 0;
		}
		string text = mBOJDGNMEIC.KDILHCGDOAC();
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning($"[DarKovTimeline] Weapon model path is empty, weaponId={WeaponId}");
			return;
		}
		_target = nOIBENINIII;
		_targetView = nOIBENINIII.DIMLPEDMIBI;
		_characterObject = BPNAMLNEDMJ;
		_originalWeaponVH = nOIBENINIII.HBGBMHBDPGK.JLKJKILKOAF;
		_hideHandle = _originalWeaponVH?.HKCDNOJILOK();
		_temporaryWeaponVH = new JFIFDPGICMO(_targetView)
		{
			BEDLNMOFOIA = text,
			JKCOFNDNCDI = nOIBENINIII.KDNGOJBGBPC.IODODMBCHPI
		};
		KPBMIKECGNI(_temporaryWeaponVH, mBOJDGNMEIC);
	}

	private bool AKFGHJGMHHL()
	{
		if (_target != null && !_target.PCEENLDJAOB && _characterObject != null && _target.DIMLPEDMIBI == _targetView && _target.HBGBMHBDPGK?.JLKJKILKOAF == _originalWeaponVH && _targetView.MPLBMOBPADA(out var BPNAMLNEDMJ) && BPNAMLNEDMJ == _characterObject)
		{
			if (_originalWeaponLoaded)
			{
				if (_originalWeaponVH.MPLBMOBPADA(out var BPNAMLNEDMJ2) && BPNAMLNEDMJ2 != null)
				{
					return BPNAMLNEDMJ2 == _originalWeaponObject;
				}
				return false;
			}
			return true;
		}
		return false;
	}
}
