using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

public class MKDGDPNEILH : OJGDKOKJOID
{
	private readonly Vector3 CMOBGDEFCME;

	private readonly float DEFLMMOGHLJ;

	private TweenerCore<Vector3, Vector3, VectorOptions> NPCHHNHDMCO;

	[CompilerGenerated]
	private void KFMINABJCAP(Vector3 IMBDBDFDNLH)
	{
		FGHIOHCPJCF.JILALONNJLE.BMPKMJAHGJB = IMBDBDFDNLH;
	}

	public override bool EJDNGDNKGOK()
	{
		return true;
	}

	public override void DGFCIHCNDKP()
	{
		base.DGFCIHCNDKP();
		NPCHHNHDMCO = DOTween.To(() => FGHIOHCPJCF.JILALONNJLE.BMPKMJAHGJB, (Vector3 IMBDBDFDNLH) =>
		{
			FGHIOHCPJCF.JILALONNJLE.BMPKMJAHGJB = IMBDBDFDNLH;
		}, CMOBGDEFCME, DEFLMMOGHLJ).OnComplete(() =>
		{
			HOBJOPKIAIN(JEOCDBIGPGD: true);
		});
	}

	[CompilerGenerated]
	private Vector3 DNPEOLCMIGH()
	{
		return FGHIOHCPJCF.JILALONNJLE.BMPKMJAHGJB;
	}

	public override void Update()
	{
	}

	[CompilerGenerated]
	private void JDLFAECJOMG()
	{
		HOBJOPKIAIN(JEOCDBIGPGD: true);
	}

	public MKDGDPNEILH(FOLIEOFGDCF HLENOEFFOKD, Vector3 LLMIPOFIFOC, float MKLGCENPBKL)
		: base(HLENOEFFOKD, 0L)
	{
		CMOBGDEFCME = LLMIPOFIFOC;
		DEFLMMOGHLJ = MKLGCENPBKL;
	}
}
