using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class JCIHICCNEEC
{
	private enum PBKKKCHENOD
	{
		Waiting,
		Running
	}

	private Vector3 ACMABJBNJGN;

	private Vector3 JKPDCOOEBOF;

	private Vector3 EOCDPIKNHPH = new Vector3(1f, 0.5f, 2.5f);

	private Vector3 FIDFIEHCEEN = new Vector3(1.5f, 4f, 0f);

	private float DDEBMIHNOIG = 2f;

	private float NGHBLNOABIL;

	private bool DPKHCMENPGB;

	private bool AFJOANNIKLD;

	private OGNDAJIEOHA PEIMNEINELE;

	private HNOIJIAPLAD JPAPDACHEFJ;

	private Camera ONNNJLAIGJN;

	private PBKKKCHENOD HMCJBLDGELA;

	private void OJOIMJPPMJE()
	{
		if (JPAPDACHEFJ.ENDFLPADDOP == 1)
		{
			string[] array = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB?.PHDKKKAFLOB.Split(',');
			ACMABJBNJGN = default;
			if (array != null && array.Length > 11)
			{
				ACMABJBNJGN.x = float.Parse(array[0]);
				ACMABJBNJGN.y = float.Parse(array[1]);
				ACMABJBNJGN.z = float.Parse(array[2]);
				JKPDCOOEBOF.x = float.Parse(array[3]);
				JKPDCOOEBOF.y = float.Parse(array[4]);
				JKPDCOOEBOF.z = float.Parse(array[5]);
				EOCDPIKNHPH.x = float.Parse(array[6]);
				EOCDPIKNHPH.y = float.Parse(array[7]);
				EOCDPIKNHPH.z = float.Parse(array[8]);
				FIDFIEHCEEN.x = float.Parse(array[9]);
				FIDFIEHCEEN.y = float.Parse(array[10]);
				FIDFIEHCEEN.z = float.Parse(array[11]);
			}
			AFJOANNIKLD = true;
		}
	}

	public void GCOIBHGFMOC()
	{
		DPKHCMENPGB = false;
		AFJOANNIKLD = false;
		HMCJBLDGELA = PBKKKCHENOD.Waiting;
	}

	public void AENHKHJFPGO(bool ECCIJLBBHKB)
	{
		DPKHCMENPGB = ECCIJLBBHKB;
	}

	public void JKPOLGIIHBB()
	{
		if (ONNNJLAIGJN == null || DPKHCMENPGB)
		{
			return;
		}
		if (CHAOCDLJAHP(ONNNJLAIGJN.transform.position, ONNNJLAIGJN.transform.eulerAngles))
		{
			NKPCJIMOOLG.CKHGCCLDHFA("彩蛋触发进入触发区域" + NGHBLNOABIL);
			NGHBLNOABIL += Time.deltaTime;
			if (NGHBLNOABIL > DDEBMIHNOIG && !DPKHCMENPGB)
			{
				NKPCJIMOOLG.CKHGCCLDHFA("彩蛋触发成功");
				DPKHCMENPGB = true;
				Singleton<MessageSystemEx>.Instance.SendMessage(89u, Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM);
			}
		}
		else
		{
			NGHBLNOABIL = 0f;
		}
	}

	public void LPGHBBNLIFA(OGNDAJIEOHA LBAGFFMFJLC, HNOIJIAPLAD PLIAKPIMEOB)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		JPAPDACHEFJ = PLIAKPIMEOB;
		AFJOANNIKLD = false;
		DPKHCMENPGB = false;
		ONNNJLAIGJN = Camera.main;
		HMCJBLDGELA = PBKKKCHENOD.Waiting;
		OJOIMJPPMJE();
	}

	public void Update()
	{
		CBGCKFPBOGP();
		if (HMCJBLDGELA == PBKKKCHENOD.Running)
		{
			JKPOLGIIHBB();
		}
	}

	private bool CHAOCDLJAHP(Vector3 OPADFCOKLIM, Vector3 DHGMFPJDFNG)
	{
		Vector3 vector = ACMABJBNJGN - EOCDPIKNHPH / 2f;
		Vector3 vector2 = ACMABJBNJGN + EOCDPIKNHPH / 2f;
		if (!(OPADFCOKLIM.x >= vector.x) || !(OPADFCOKLIM.x <= vector2.x) || !(OPADFCOKLIM.y >= vector.y) || !(OPADFCOKLIM.y <= vector2.y) || !(OPADFCOKLIM.z >= vector.z) || !(OPADFCOKLIM.z <= vector2.z))
		{
			return false;
		}
		Vector3 vector3 = JKPDCOOEBOF - FIDFIEHCEEN / 2f;
		Vector3 vector4 = JKPDCOOEBOF + FIDFIEHCEEN / 2f;
		float num = Mathf.Repeat(DHGMFPJDFNG.x, 360f);
		float num2 = Mathf.Repeat(DHGMFPJDFNG.y, 360f);
		Mathf.Repeat(DHGMFPJDFNG.z, 360f);
		if (num >= vector3.x && num <= vector4.x && num2 >= vector3.y)
		{
			return num2 <= vector4.y;
		}
		return false;
	}

	private void CBGCKFPBOGP()
	{
		if (AFJOANNIKLD)
		{
			bool flag = Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB && (Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE?.PBGMBLADPAK ?? false);
			HMCJBLDGELA = (flag ? PBKKKCHENOD.Running : PBKKKCHENOD.Waiting);
		}
	}
}
