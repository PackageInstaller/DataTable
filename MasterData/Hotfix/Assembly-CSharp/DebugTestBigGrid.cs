using System.Collections.Generic;
using LogEngine;
using TMPro;
using UnityEngine;

public class DebugTestBigGrid : MonoBehaviour
{
	[SerializeField]
	private int gridX;

	[SerializeField]
	private int gridY;

	[SerializeField]
	private TextMeshPro textTmp;

	[SerializeField]
	private MeshRenderer meshRender;

	private PIFHADPEADL CENOLDILHME = new PIFHADPEADL();

	private int FMBDGOBBKKO = Shader.PropertyToID("_BaseColor");

	private NCNLJOAEJGK MPPLOEEBFJH;

	private DebugDzGridTools BLLECEFLJNB;

	private float MCDAKDBJJPP = 6f;

	public int inputArea;

	private void OLIGDAPLEDD()
	{
		DebugDzPlayerInput.PPAGKCHELEI(MPPLOEEBFJH.HMAFMFPMMAA, MPPLOEEBFJH.PDJKLHDPGMC, MPPLOEEBFJH.KLCPEBDGJAM);
	}

	public void ANNJIIBNGBM(NCNLJOAEJGK JCMPGFFGENB, DebugDzGridTools NGIGGDEBDNM)
	{
		BLLECEFLJNB = NGIGGDEBDNM;
		JAIJAOGNCNJ(JCMPGFFGENB);
		DLPEGELMGHI.KCBMKDGKMIG(ref CENOLDILHME, NGIGGDEBDNM.gridDebugTestMode);
		CENOLDILHME?.MBHDJOMMFJI(this, JCMPGFFGENB, NGIGGDEBDNM);
	}

	private void JAIJAOGNCNJ(NCNLJOAEJGK JCMPGFFGENB)
	{
		MPPLOEEBFJH = JCMPGFFGENB;
		gridX = JCMPGFFGENB.HMAFMFPMMAA;
		gridY = JCMPGFFGENB.PDJKLHDPGMC;
		inputArea = JCMPGFFGENB.PPPFEEDEDIK();
		transform.localScale = new Vector3(0.175f, 0.01f, 0.175f);
		gameObject.name = $"{gridX},{gridY}";
		transform.position = OEOECJDKKGM.JBMGCHNFEPO(new Vector3((int)JCMPGFFGENB.HMAFMFPMMAA, JCMPGFFGENB.KLCPEBDGJAM.AEGDKGKFIEC() + 0.05f, (int)JCMPGFFGENB.PDJKLHDPGMC));
	}

	public bool LMKEAPEJLDB(DebugDzGridTools OHOBGIGFMNL)
	{
		return CENOLDILHME.LMKEAPEJLDB(MPPLOEEBFJH, OHOBGIGFMNL);
	}

	private void Update()
	{
		if (MPPLOEEBFJH != null && CENOLDILHME != null && CENOLDILHME.ADCIBMMBNGG())
		{
			MHDKOEMEKDJ();
		}
	}

	public void GMFAHCGMBKB(bool JMIBAFKJDJF)
	{
		textTmp.gameObject.SetActive(JMIBAFKJDJF);
	}

	private void PDMOCHEHLBP()
	{
		if (!DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(inputArea, out var FDDMBOMMIPI) || FDDMBOMMIPI.FADDPAHOPEG(MPPLOEEBFJH.HMAFMFPMMAA, MPPLOEEBFJH.PDJKLHDPGMC))
		{
			return;
		}
		LoggerHelper.Error($"地格 X = {MPPLOEEBFJH.HMAFMFPMMAA} Y = {MPPLOEEBFJH.PDJKLHDPGMC} 生成错误 重现生成测试 ");
		Dictionary<uint, int> NGJNEPCFBAB = new Dictionary<uint, int>();
		FDDMBOMMIPI.NPILHIBIGDM(ref NGJNEPCFBAB);
		foreach (KeyValuePair<uint, int> item in NGJNEPCFBAB)
		{
			LoggerHelper.Error($"地格 X = {OEOECJDKKGM.PNLPOAPCPPF(item.Key)} Y = {OEOECJDKKGM.MGPCLHCKCHA(item.Key)} Area = {FDDMBOMMIPI.DNFLJBBMKBJ} ");
		}
	}

	public void GPAHFGCPCKK(Color DEMILDDLMBN, float NCAKKBGLALN = 0.1f)
	{
		DEMILDDLMBN.a = NCAKKBGLALN;
		meshRender.material.SetColor(FMBDGOBBKKO, DEMILDDLMBN);
	}

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		textTmp.text = EFAOABPGIJN;
	}

	private void MHDKOEMEKDJ()
	{
		CENOLDILHME?.MBHDJOMMFJI(this, MPPLOEEBFJH, BLLECEFLJNB);
	}
}
