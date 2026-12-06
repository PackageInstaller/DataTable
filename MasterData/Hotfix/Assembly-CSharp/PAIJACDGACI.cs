using System;
using System.Runtime.CompilerServices;
using DarkSpace;
using UnityEngine;

public struct PAIJACDGACI
{
	public uint MAHFFPNNFGN;

	public string AIAFJJENNMK;

	public bool IBFDHOPAOCD;

	public bool DONONKGOCEO;

	private Vector3 LECFINBNEIO;

	private Vector3 NFLIDGCEFJC;

	public Func<Vector3> MEAONFEGEPP;

	public float NEBCDGGKCNO;

	public float CHNANAEALBD;

	public float OJIMHPFKEMA;

	public bool OHIJFGOFOPE;

	public Func<bool> FHFJIOILILC;

	[CompilerGenerated]
	private static readonly PAIJACDGACI DHFKBMIMBHH__BackingField = new PAIJACDGACI
	{
		IBFDHOPAOCD = false,
		DONONKGOCEO = false,
		LECFINBNEIO = Vector3.zero,
		NFLIDGCEFJC = Vector3.zero,
		MEAONFEGEPP = null,
		FHFJIOILILC = null,
		NEBCDGGKCNO = 0f,
		CHNANAEALBD = 1f,
		OJIMHPFKEMA = 0f,
		MAHFFPNNFGN = 0u,
		AIAFJJENNMK = null
	};

	public Vector3 ADFJIOPPCGK => LECFINBNEIO + NFLIDGCEFJC;

	public static PAIJACDGACI KFEPNBEHGIC
	{
		[CompilerGenerated]
		get
		{
			return DHFKBMIMBHH__BackingField;
		}
	}

	public static PAIJACDGACI KCOFDBJFLGB(DecoPerformFxParam OGAPLOFFIFO)
	{
		PAIJACDGACI result = default;
		result.COLDJCAAFOG(OGAPLOFFIFO);
		return result;
	}

	public void COLDJCAAFOG(MKLCJPHLKMM OGAPLOFFIFO)
	{
		MAHFFPNNFGN = OGAPLOFFIFO.BJHIGAPDGBP;
		LECFINBNEIO = new Vector3(0f, (float)OGAPLOFFIFO.MJMKHCINJNN * 0.001f, 0f);
		DONONKGOCEO = OGAPLOFFIFO.HLJGDNKIOAH == 1;
		CHNANAEALBD = (float)OGAPLOFFIFO.OEJAKHMGNKM / 100f;
		OJIMHPFKEMA = (float)OGAPLOFFIFO.EKNONIGBGPK / 1000f;
		AIAFJJENNMK = OGAPLOFFIFO.OEHBJHOIKDN;
	}

	public void COLDJCAAFOG(DecoPerformFxParam GBBENDBFPCE)
	{
		MAHFFPNNFGN = GBBENDBFPCE.dzAssetID;
		NEBCDGGKCNO = GBBENDBFPCE.delayTime;
		NFLIDGCEFJC = GBBENDBFPCE.offset;
		IBFDHOPAOCD = GBBENDBFPCE.followBind;
	}
}
