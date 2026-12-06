using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;

public class ACHBEDHPDHF : LBLOGPKEDLI
{
	protected bool PMFMFHHHBGC;

	private fixV3 LECFINBNEIO = fixV3.zero;

	private fixV3 KDDPCDIDJOD = fixV3.zero;

	private fixV3 MDEEOGIBMIF = fixV3.one;

	public override BLFLIPEJEAF MJFOKKLDAHN
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void IFPIJFKEAFN(PKMPPCKFFBA CDIIEDDILEP)
	{
		if (CDIIEDDILEP.COFKKJLBOOH.GPKNPHMNDLE == null || CDIIEDDILEP.COFKKJLBOOH.GPKNPHMNDLE.Count == 0)
		{
			return;
		}
		if (HJLLBCJBOJF(CDIIEDDILEP.COFKKJLBOOH.GPKNPHMNDLE, PMFMFHHHBGC, out var LEHPBBOHHCK, out var FHKLNNHCFIG, out var DOEHDCHMCKN))
		{
			PADJHECFOCO(LEHPBBOHHCK, ref FHKLNNHCFIG, ref DOEHDCHMCKN);
			return;
		}
		foreach (var (iHCHOJFOAAJ, iNBEPFFJIJG) in LEHPBBOHHCK)
		{
			JKPFGPHNHNE.EDOBMDCJEDJ.JDAJJEELHDF(iHCHOJFOAAJ, iNBEPFFJIJG);
		}
	}

	private bool FOAONKGEGFK(int JFDBEBMJNEE, string BLBAOLKJKLI, ref fixV3 PDHLMMLEFML)
	{
		string[] array = BLBAOLKJKLI.Split(',');
		if (array.Length < 3)
		{
			ICGIBJMKKJL.HCACLDKOOCC("Index:{0}, 参数:{1}无法解析成Vector3", JFDBEBMJNEE, BLBAOLKJKLI);
			return false;
		}
		if (!float.TryParse(array[0], out var result))
		{
			ICGIBJMKKJL.HCACLDKOOCC("Index:{0}, 参数:{1}无法解析出X", JFDBEBMJNEE, BLBAOLKJKLI);
			return false;
		}
		if (!float.TryParse(array[1], out var result2))
		{
			ICGIBJMKKJL.HCACLDKOOCC("Index:{0}, 参数:{1}无法解析出Y", JFDBEBMJNEE, BLBAOLKJKLI);
			return false;
		}
		if (!float.TryParse(array[2], out var result3))
		{
			ICGIBJMKKJL.HCACLDKOOCC("Index:{0}, 参数:{1}无法解析出Z", JFDBEBMJNEE, BLBAOLKJKLI);
			return false;
		}
		PDHLMMLEFML = fixV3.MEKONCAOKFG(new Vector3(result, result2, result3));
		return true;
	}

	protected override void PBNECOCHBGP(JGPJCNIDCEF JCHFKGHKDAF)
	{
		PMFMFHHHBGC = JCHFKGHKDAF.OCBMHPLNEGK != 0;
		string[] array = JCHFKGHKDAF.PEMFHGIGLOO.Split(';');
		if (array.Length < 4)
		{
			ICGIBJMKKJL.HCACLDKOOCC("参数长度不符合预期, param:{0}", JCHFKGHKDAF.PEMFHGIGLOO);
			return;
		}
		int num = 0;
		string text = array[num];
		if (!uint.TryParse(text, out var _))
		{
			ICGIBJMKKJL.HCACLDKOOCC("Index:{0}, 参数:{1}无法解析成掉落包Id", num, text);
		}
		num = 1;
		text = array[num];
		FOAONKGEGFK(num, text, ref LECFINBNEIO);
		num = 2;
		text = array[num];
		FOAONKGEGFK(num, text, ref KDDPCDIDJOD);
		num = 3;
		text = array[num];
		FOAONKGEGFK(num, text, ref MDEEOGIBMIF);
		MAOHHLJACDI.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.ChildOffsetSet, KBCCFPEPHBO.MEKONCAOKFG(IMBDBDFDNLH: true)));
		MAOHHLJACDI.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.ChildPosSet, LECFINBNEIO));
		MAOHHLJACDI.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.ChildRotateSet, KDDPCDIDJOD));
		MAOHHLJACDI.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.ChildScaleSet, MDEEOGIBMIF));
	}

	public ACHBEDHPDHF(BDMBBEEBBJP JFBOPDPJMIN)
		: base(JFBOPDPJMIN)
	{
	}

	private void PADJHECFOCO(List<(uint, int)> LEHPBBOHHCK, ref float FHKLNNHCFIG, ref Dictionary<uint, float> DOEHDCHMCKN)
	{
		DMAIBPDOCDD.BPPADJBBEHI.OPIMDFJHOPG(DMAIBPDOCDD.BPPADJBBEHI.DBHAIBEFPEP, out var DDFADAHHMOJ);
		Vector3 forward = Vector3.forward;
		Transform transform = null;
		if (MAOHHLJACDI.DIMLPEDMIBI.HKIAHPPIIPP)
		{
			transform = MAOHHLJACDI.DIMLPEDMIBI.FMFKPIGFEJD;
			forward = transform.rotation * Quaternion.Euler(KDDPCDIDJOD.DABFGEAIMIC()) * Vector3.forward;
		}
		else
		{
			forward = MAOHHLJACDI.COAJIAIFHLN.KJHBGFCCFCE;
		}
		Vector3 normalized = BJOGNKHIHCD.EGAJPICCDIK(forward, -90f, Vector3.up).normalized;
		normalized.y = 0f;
		foreach (var item3 in LEHPBBOHHCK)
		{
			uint item = item3.Item1;
			int item2 = item3.Item2;
			Vector3 vector = fixV3.NHLIFFEIEPA(LECFINBNEIO, IPDOOONLBFL.HHFMPOOCNNB).DABFGEAIMIC();
			Vector3 zero = Vector3.zero;
			zero = ((!(transform != null)) ? (MAOHHLJACDI.COAJIAIFHLN.NNIKPDKALCI + vector) : transform.TransformPoint(vector));
			BJOGNKHIHCD bJOGNKHIHCD = BJOGNKHIHCD.HKLHANAMGJN(zero, DDFADAHHMOJ, item, item2);
			float num = DOEHDCHMCKN.get_Item(item);
			bJOGNKHIHCD.FEEJPOONKEC(normalized, num + FHKLNNHCFIG, num);
		}
	}

	protected override void OONPKLNIDAK()
	{
		MAOHHLJACDI.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.ChildOffsetSet, KBCCFPEPHBO.MEKONCAOKFG(IMBDBDFDNLH: false)));
		base.OONPKLNIDAK();
	}
}
