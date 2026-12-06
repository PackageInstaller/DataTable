using UnityEngine;

public class DebugTestSmallGrid : MonoBehaviour
{
	[SerializeField]
	public int gridX;

	[SerializeField]
	public int gridY;

	[SerializeField]
	public int offSetX;

	[SerializeField]
	public int offSetY;

	[SerializeField]
	private MeshRenderer meshRender;

	private HEDKKMDCKJH GEEBNLILOEB = new HEDKKMDCKJH();

	private int FMBDGOBBKKO = Shader.PropertyToID("_BaseColor");

	private NCNLJOAEJGK MPPLOEEBFJH;

	private void JAIJAOGNCNJ(int MDLJCPCEJCM, int JNMGEKPDOCF, BLLPPACJLHH CJOKJMGDBHP)
	{
		NCNLJOAEJGK nCNLJOAEJGK = (MPPLOEEBFJH = CJOKJMGDBHP.NDANKCNOFPL);
		int num = nCNLJOAEJGK.HMAFMFPMMAA * IPDOOONLBFL.CHKHMIDPCPO;
		int num2 = nCNLJOAEJGK.PDJKLHDPGMC * IPDOOONLBFL.CHKHMIDPCPO;
		offSetX = MDLJCPCEJCM;
		offSetY = JNMGEKPDOCF;
		gridX = num + MDLJCPCEJCM;
		gridY = num2 + JNMGEKPDOCF;
		transform.localScale = Vector3.one / transform.parent.lossyScale.x * 0.029f;
		gameObject.name = $"{gridX} | {gridY}-----{offSetX} | {offSetY}";
		transform.position = new Vector3((float)gridX * 0.3f + 0.15f, CJOKJMGDBHP.NDANKCNOFPL.KLCPEBDGJAM.AEGDKGKFIEC() + 0.15f, (float)gridY * 0.3f + 0.15f);
	}

	public void GPAHFGCPCKK(Color DEMILDDLMBN)
	{
		meshRender.material.SetColor(FMBDGOBBKKO, DEMILDDLMBN);
	}

	public void ANNJIIBNGBM(int MDLJCPCEJCM, int JNMGEKPDOCF, BLLPPACJLHH CJOKJMGDBHP)
	{
		JAIJAOGNCNJ(MDLJCPCEJCM, JNMGEKPDOCF, CJOKJMGDBHP);
		DLPEGELMGHI.NLKEIGCOMGH(ref GEEBNLILOEB, CJOKJMGDBHP.OHOBGIGFMNL.gridDebugTestMode);
		GEEBNLILOEB?.MBHDJOMMFJI(this, MDLJCPCEJCM, JNMGEKPDOCF, CJOKJMGDBHP);
	}

	private void PDMOCHEHLBP()
	{
		DKJAJHIHMBN.AOHGFNIPALO(gridX, gridY, MPPLOEEBFJH.BEKHOLNEJPB ? 1 : 0);
	}
}
