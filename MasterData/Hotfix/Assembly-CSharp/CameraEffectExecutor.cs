using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

[SaveDuringPlay]
[AddComponentMenu("")]
[ExecuteInEditMode]
public class CameraEffectExecutor : CinemachineExtension
{
	private abstract class IAFJNBBHMAN
	{
		public virtual void NPDMGKJOMDO()
		{
		}

		protected IAFJNBBHMAN()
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

		public abstract bool KKBICIOBNFF(CinemachineVirtualCameraBase ADKKEJKGCMJ, CinemachineCore.Stage FGFDEEDIBAO, ref CameraState HMEADPFGPBP, float PHLIBECGKMO);
	}

	private class DDJPCDELLMN : IAFJNBBHMAN
	{
		public Vector3 MKEMAJFGGCH;

		public Vector3 CCBDBCBJKCG;

		public Vector3 LLKOLAIIBDB;

		public Vector3 NDAMGFHNMKI;

		public float MKLGCENPBKL;

		public AnimationCurve PGOKBCDFBNF;

		private float NILEEKBAFOE;

		public override bool KKBICIOBNFF(CinemachineVirtualCameraBase ADKKEJKGCMJ, CinemachineCore.Stage FGFDEEDIBAO, ref CameraState HMEADPFGPBP, float PHLIBECGKMO)
		{
			if (FGFDEEDIBAO == CinemachineCore.Stage.Noise && MKLGCENPBKL > 0f)
			{
				NILEEKBAFOE += PHLIBECGKMO;
				float num = PGOKBCDFBNF.Evaluate(NILEEKBAFOE / MKLGCENPBKL);
				Vector3 vector = MKEMAJFGGCH * num;
				HMEADPFGPBP.PositionCorrection += HMEADPFGPBP.CorrectedOrientation * vector;
				Quaternion quaternion = Quaternion.Euler(LLKOLAIIBDB * num);
				HMEADPFGPBP.OrientationCorrection *= quaternion;
			}
			return NILEEKBAFOE >= MKLGCENPBKL;
		}

		public override void NPDMGKJOMDO()
		{
			NILEEKBAFOE = 0f;
			MKEMAJFGGCH.x += CCBDBCBJKCG.x * Random.Range(-1f, 1f);
			MKEMAJFGGCH.y += CCBDBCBJKCG.y * Random.Range(-1f, 1f);
			MKEMAJFGGCH.z += CCBDBCBJKCG.z * Random.Range(-1f, 1f);
			LLKOLAIIBDB.x += NDAMGFHNMKI.x * Random.Range(-1f, 1f);
			LLKOLAIIBDB.y += NDAMGFHNMKI.y * Random.Range(-1f, 1f);
			LLKOLAIIBDB.z += NDAMGFHNMKI.z * Random.Range(-1f, 1f);
		}

		public DDJPCDELLMN()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
	}

	private class OOOHGDBAGPK : IAFJNBBHMAN
	{
		private float NILEEKBAFOE;

		private int CLJAGNNBCDP;

		public float CHIBCKIBLAC;

		public float PBGFEJEDLIJ;

		public Vector3 MKEMAJFGGCH;

		public DLKCFCPAFPC HNPGOLMJMEE;

		public override bool KKBICIOBNFF(CinemachineVirtualCameraBase ADKKEJKGCMJ, CinemachineCore.Stage FGFDEEDIBAO, ref CameraState DCNCKLOKFJM, float PHLIBECGKMO)
		{
			if (FGFDEEDIBAO == CinemachineCore.Stage.Noise)
			{
				NILEEKBAFOE += PHLIBECGKMO;
				if (CLJAGNNBCDP == 0)
				{
					if (CHIBCKIBLAC > 0f)
					{
						float num = NMOGGJMEPDP.MDPAEEALCPA(HNPGOLMJMEE, NILEEKBAFOE / CHIBCKIBLAC);
						DCNCKLOKFJM.PositionCorrection += DCNCKLOKFJM.CorrectedOrientation * (MKEMAJFGGCH * num);
					}
					else
					{
						DCNCKLOKFJM.PositionCorrection += DCNCKLOKFJM.CorrectedOrientation * MKEMAJFGGCH;
					}
					if (NILEEKBAFOE > CHIBCKIBLAC)
					{
						NILEEKBAFOE = 0f;
						CLJAGNNBCDP++;
					}
				}
				else if (CLJAGNNBCDP == 1)
				{
					DCNCKLOKFJM.PositionCorrection += DCNCKLOKFJM.CorrectedOrientation * MKEMAJFGGCH;
					if (NILEEKBAFOE > PBGFEJEDLIJ)
					{
						NILEEKBAFOE = 0f;
						CLJAGNNBCDP++;
					}
				}
				else if (CLJAGNNBCDP == 2)
				{
					if (CHIBCKIBLAC > 0f)
					{
						float num2 = 1f - NMOGGJMEPDP.MDPAEEALCPA(HNPGOLMJMEE, NILEEKBAFOE / CHIBCKIBLAC);
						DCNCKLOKFJM.PositionCorrection += DCNCKLOKFJM.CorrectedOrientation * (MKEMAJFGGCH * num2);
					}
					else
					{
						DCNCKLOKFJM.PositionCorrection += DCNCKLOKFJM.CorrectedOrientation * MKEMAJFGGCH;
					}
					if (NILEEKBAFOE > CHIBCKIBLAC)
					{
						return true;
					}
				}
			}
			return false;
		}

		public OOOHGDBAGPK()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}

		public override void NPDMGKJOMDO()
		{
			NILEEKBAFOE = 0f;
			CLJAGNNBCDP = 0;
		}
	}

	private class LGNDHGIMBHA : IAFJNBBHMAN
	{
		public RandomShakeData HOENJLJCCAE;

		private float NILEEKBAFOE;

		private Vector3 FIKGBNBAOAI = Vector3.zero;

		private Vector3 DOKPCFIJHEH = Vector3.zero;

		private Vector3 MKEMAJFGGCH = Vector3.zero;

		private Vector3 CGCDEOAOIAO = Vector3.zero;

		private Vector3 LNDHDDEJPAJ = Vector3.zero;

		public override void NPDMGKJOMDO()
		{
			NILEEKBAFOE = 0f;
			float num = HOENJLJCCAE.frequencyAttenuation.Evaluate(0f);
			FIKGBNBAOAI.x = ((HOENJLJCCAE.frequency.x <= 0f) ? 0f : (1f / (HOENJLJCCAE.frequency.x * num)));
			FIKGBNBAOAI.y = ((HOENJLJCCAE.frequency.y <= 0f) ? 0f : (1f / (HOENJLJCCAE.frequency.y * num)));
			FIKGBNBAOAI.z = ((HOENJLJCCAE.frequency.z <= 0f) ? 0f : (1f / (HOENJLJCCAE.frequency.z * num)));
			float num2 = HOENJLJCCAE.amplitudeAttenuation.Evaluate(0f);
			MKEMAJFGGCH.x = (HOENJLJCCAE.amplitude.x + HOENJLJCCAE.amplitudeRandom.x * Random.Range(-1f, 1f)) * num2;
			MKEMAJFGGCH.y = (HOENJLJCCAE.amplitude.y + HOENJLJCCAE.amplitudeRandom.y * Random.Range(-1f, 1f)) * num2;
			MKEMAJFGGCH.z = (HOENJLJCCAE.amplitude.z + HOENJLJCCAE.amplitudeRandom.z * Random.Range(-1f, 1f)) * num2;
			float num3 = HOENJLJCCAE.rotationAttenuation.Evaluate(0f);
			CGCDEOAOIAO.x = (HOENJLJCCAE.rotation.x + HOENJLJCCAE.rotationRandom.x * Random.Range(-1f, 1f)) * num3;
			CGCDEOAOIAO.y = (HOENJLJCCAE.rotation.y + HOENJLJCCAE.rotationRandom.y * Random.Range(-1f, 1f)) * num3;
			CGCDEOAOIAO.z = (HOENJLJCCAE.rotation.z + HOENJLJCCAE.rotationRandom.z * Random.Range(-1f, 1f)) * num3;
		}

		public override bool KKBICIOBNFF(CinemachineVirtualCameraBase ADKKEJKGCMJ, CinemachineCore.Stage FGFDEEDIBAO, ref CameraState HMEADPFGPBP, float PHLIBECGKMO)
		{
			if (FGFDEEDIBAO == CinemachineCore.Stage.Noise && HOENJLJCCAE.duration > 0f)
			{
				NILEEKBAFOE += PHLIBECGKMO;
				DOKPCFIJHEH += Vector3.one * PHLIBECGKMO;
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				float time = NILEEKBAFOE / HOENJLJCCAE.duration;
				float num = HOENJLJCCAE.frequencyAttenuation.Evaluate(time);
				float num2 = HOENJLJCCAE.amplitudeAttenuation.Evaluate(time);
				float num3 = HOENJLJCCAE.rotationAttenuation.Evaluate(time);
				if (HOENJLJCCAE.frequency.x > 0f)
				{
					if (DOKPCFIJHEH.x > FIKGBNBAOAI.x)
					{
						LNDHDDEJPAJ.x += MKEMAJFGGCH.x * HOENJLJCCAE.amplitudeXCurve.Evaluate(1f);
						DOKPCFIJHEH.x -= FIKGBNBAOAI.x;
						FIKGBNBAOAI.x = 1f / (HOENJLJCCAE.frequency.x * num);
						MKEMAJFGGCH.x = (HOENJLJCCAE.amplitude.x + HOENJLJCCAE.amplitudeRandom.x * Random.Range(-1f, 1f)) * num2;
						CGCDEOAOIAO.x = (HOENJLJCCAE.rotation.x + HOENJLJCCAE.rotationRandom.x * Random.Range(-1f, 1f)) * num3;
					}
					float time2 = DOKPCFIJHEH.x / FIKGBNBAOAI.x;
					zero.x = LNDHDDEJPAJ.x + MKEMAJFGGCH.x * HOENJLJCCAE.amplitudeXCurve.Evaluate(time2);
					zero2.x = CGCDEOAOIAO.x * HOENJLJCCAE.rotationXCurve.Evaluate(time2);
				}
				if (HOENJLJCCAE.frequency.y > 0f)
				{
					if (DOKPCFIJHEH.y > FIKGBNBAOAI.y)
					{
						LNDHDDEJPAJ.y += MKEMAJFGGCH.y * HOENJLJCCAE.amplitudeYCurve.Evaluate(1f);
						DOKPCFIJHEH.y -= FIKGBNBAOAI.y;
						FIKGBNBAOAI.y = 1f / (HOENJLJCCAE.frequency.y * num);
						MKEMAJFGGCH.y = (HOENJLJCCAE.amplitude.y + HOENJLJCCAE.amplitudeRandom.y * Random.Range(-1f, 1f)) * num2;
						CGCDEOAOIAO.y = (HOENJLJCCAE.rotation.y + HOENJLJCCAE.rotationRandom.y * Random.Range(-1f, 1f)) * num3;
					}
					float time3 = DOKPCFIJHEH.y / FIKGBNBAOAI.y;
					zero.y = LNDHDDEJPAJ.y + MKEMAJFGGCH.y * HOENJLJCCAE.amplitudeYCurve.Evaluate(time3);
					zero2.y = CGCDEOAOIAO.y * HOENJLJCCAE.rotationYCurve.Evaluate(time3);
				}
				if (HOENJLJCCAE.frequency.z > 0f)
				{
					if (DOKPCFIJHEH.z > FIKGBNBAOAI.z)
					{
						LNDHDDEJPAJ.z += MKEMAJFGGCH.z * HOENJLJCCAE.amplitudeZCurve.Evaluate(1f);
						DOKPCFIJHEH.z -= FIKGBNBAOAI.z;
						FIKGBNBAOAI.z = 1f / (HOENJLJCCAE.frequency.z * num);
						MKEMAJFGGCH.z = (HOENJLJCCAE.amplitude.z + HOENJLJCCAE.amplitudeRandom.z * Random.Range(-1f, 1f)) * num2;
						CGCDEOAOIAO.z = (HOENJLJCCAE.rotation.z + HOENJLJCCAE.rotationRandom.z * Random.Range(-1f, 1f)) * num3;
					}
					float time4 = DOKPCFIJHEH.z / FIKGBNBAOAI.z;
					zero.z = LNDHDDEJPAJ.z + MKEMAJFGGCH.z * HOENJLJCCAE.amplitudeZCurve.Evaluate(time4);
					zero2.z = CGCDEOAOIAO.z * HOENJLJCCAE.rotationZCurve.Evaluate(time4);
				}
				HMEADPFGPBP.PositionCorrection += HMEADPFGPBP.CorrectedOrientation * zero;
				Quaternion quaternion = Quaternion.Euler(zero2);
				HMEADPFGPBP.OrientationCorrection *= quaternion;
			}
			return NILEEKBAFOE >= HOENJLJCCAE.duration;
		}
	}

	private List<IAFJNBBHMAN> NNMAODLOAOP = new List<IAFJNBBHMAN>(4);

	public static CameraEffectExecutor GMBACJEEACH(GameObject BPNAMLNEDMJ)
	{
		CameraEffectExecutor cameraEffectExecutor = BPNAMLNEDMJ.GetComponent<CameraEffectExecutor>();
		if (cameraEffectExecutor == null)
		{
			cameraEffectExecutor = BPNAMLNEDMJ.AddComponent<CameraEffectExecutor>();
		}
		return cameraEffectExecutor;
	}

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase ADKKEJKGCMJ, CinemachineCore.Stage FGFDEEDIBAO, ref CameraState DCNCKLOKFJM, float PHLIBECGKMO)
	{
		for (int num = NNMAODLOAOP.Count - 1; num >= 0; num--)
		{
			if (NNMAODLOAOP.get_Item(num).KKBICIOBNFF(ADKKEJKGCMJ, FGFDEEDIBAO, ref DCNCKLOKFJM, PHLIBECGKMO))
			{
				NNMAODLOAOP.RemoveAt(num);
			}
		}
	}

	public void CLEMEFJDEDL(float MKLGCENPBKL, AnimationCurve PGOKBCDFBNF, Vector3 MKEMAJFGGCH, Vector3 CCBDBCBJKCG, Vector3 LLKOLAIIBDB, Vector3 NDAMGFHNMKI)
	{
		DDJPCDELLMN dDJPCDELLMN = new DDJPCDELLMN();
		dDJPCDELLMN.MKLGCENPBKL = MKLGCENPBKL;
		dDJPCDELLMN.PGOKBCDFBNF = PGOKBCDFBNF;
		dDJPCDELLMN.MKEMAJFGGCH = MKEMAJFGGCH;
		dDJPCDELLMN.CCBDBCBJKCG = CCBDBCBJKCG;
		dDJPCDELLMN.LLKOLAIIBDB = LLKOLAIIBDB;
		dDJPCDELLMN.NDAMGFHNMKI = NDAMGFHNMKI;
		if (PGOKBCDFBNF == null)
		{
			Debug.LogError("镜头单次震动配置错误，请确定震动曲线配置正确！");
		}
		else
		{
			MKCFKGBKDEM(dDJPCDELLMN);
		}
	}

	private void MKCFKGBKDEM(IAFJNBBHMAN OEHBJHOIKDN)
	{
	}

	public void ECLFEHLHCCF(float CHIBCKIBLAC, float PBGFEJEDLIJ, Vector3 MKEMAJFGGCH, DLKCFCPAFPC PGOKBCDFBNF)
	{
		OOOHGDBAGPK oOOHGDBAGPK = new OOOHGDBAGPK();
		oOOHGDBAGPK.CHIBCKIBLAC = CHIBCKIBLAC;
		oOOHGDBAGPK.PBGFEJEDLIJ = PBGFEJEDLIJ;
		oOOHGDBAGPK.MKEMAJFGGCH = MKEMAJFGGCH;
		oOOHGDBAGPK.HNPGOLMJMEE = PGOKBCDFBNF;
		MKCFKGBKDEM(oOOHGDBAGPK);
	}

	public void AJEGPCLJHNB(RandomShakeData HOENJLJCCAE)
	{
		LGNDHGIMBHA lGNDHGIMBHA = new LGNDHGIMBHA();
		lGNDHGIMBHA.HOENJLJCCAE = HOENJLJCCAE;
		MKCFKGBKDEM(lGNDHGIMBHA);
	}

	public void NIJCKENBIHJ()
	{
		NNMAODLOAOP.Clear();
	}
}
