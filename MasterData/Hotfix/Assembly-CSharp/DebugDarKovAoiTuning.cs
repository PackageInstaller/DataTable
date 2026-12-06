using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using GF.DarKov.Aoi;
using UnityEngine;

[DisallowMultipleComponent]
public class DebugDarKovAoiTuning : DarKovMonoDebugBase<DebugDarKovAoiTuning>
{
	private const string FOMGHJHMIAA = "AOI参数";

	private const string MNEKGOOMJPG = "AOI可视化";

	private const string FJCHELGFKOL = "出圈模拟路径";

	private const string FOIPKIPDFEE = "碰撞体可视化";

	private const float MFMONHAPLKL = 25f;

	private const float BDLLOCCABHC = 55f;

	private const float OOBLDICODFG = 100f;

	private const float JPNANFCDJKL = 2f;

	public float FullRange = 25f;

	public float LiteRange = 55f;

	public float DormantRange = 100f;

	public float UnloadDelaySeconds = 2f;

	public bool EnableVisualization;

	public bool DrawBands = true;

	public bool DrawObjects = true;

	public bool DrawLinksToObserver;

	public bool DrawLabels = true;

	public float ObserverMarkerRadius = 0.5f;

	public float ObjectMarkerRadius = 0.3f;

	public float LabelHeight = 1.5f;

	public float InteractLabelHeight = 0.6f;

	public int CircleSegments = 64;

	public Color ObserverColor = new Color(0.2f, 0.9f, 1f, 0.95f);

	public Color FullColor = new Color(0.2f, 1f, 0.2f, 0.95f);

	public Color LiteColor = new Color(1f, 0.92f, 0.16f, 0.95f);

	public Color DormantColor = new Color(1f, 0.55f, 0.12f, 0.95f);

	public Color UnloadedColor = new Color(1f, 0.2f, 0.2f, 0.95f);

	public bool DrawMoverPaths;

	public bool DrawMoverLabels = true;

	public Color MoverPointColor = new Color(0.35f, 0.75f, 1f, 0.95f);

	public Color MoverPathColor = new Color(0.85f, 0.4f, 1f, 0.95f);

	public bool EnableColliderVisualization;

	public bool DrawColliderActivationRadius = true;

	public bool DrawActiveColliders = true;

	public bool DrawColliderIds;

	public Color ColliderRadiusColor = new Color(0.4f, 0.85f, 1f, 0.6f);

	public Color ActiveColliderColor = new Color(0f, 1f, 0.5f, 0.6f);

	public Color ColliderIdColor = new Color(1f, 1f, 1f, 0.8f);

	private readonly JJMHDGFFEKL DEDNLKENKCC = new JJMHDGFFEKL();

	private readonly List<CCGPGODDNDF> AHMHOJEJPMG = new List<CCGPGODDNDF>();

	private readonly List<ExportBoxData> MIABFJKMDKM = new List<ExportBoxData>();

	private readonly List<Vector3> BIKONHMIHHB = new List<Vector3>(4096);

	[SerializeField]
	private float _colliderRadiusDisplay = 60f;

	public bool PJMLFCJBKII
	{
		get
		{
			return PAPAPGHMFAH.DHGEHCGELIJ;
		}
		set
		{
			PAPAPGHMFAH.DHGEHCGELIJ = value;
		}
	}

	private LEPKCPEDLNM LILHNEJIIPL()
	{
		return PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.BBPODMIFKOJ;
	}

	private Color IGDNCEDOALG(LEECKNPICKI DCNCKLOKFJM)
	{
		return DCNCKLOKFJM switch
		{
			LEECKNPICKI.FullActive => FullColor, 
			LEECKNPICKI.LogicActiveViewLite => LiteColor, 
			LEECKNPICKI.LogicDormantViewOff => DormantColor, 
			_ => UnloadedColor, 
		};
	}

	private void DKNDJDCNLMJ()
	{
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>();
		if (pEMFKELGDOC != null)
		{
			_colliderRadiusDisplay = pEMFKELGDOC.LIPGHHJOPIF();
			return;
		}
		LEPKCPEDLNM lEPKCPEDLNM = LILHNEJIIPL();
		if (lEPKCPEDLNM != null && lEPKCPEDLNM.HKIAHPPIIPP)
		{
			_colliderRadiusDisplay = lEPKCPEDLNM.MNLDMHBPNNP;
		}
	}

	private void EOLADKIOBDA(Vector3 HFEEGBHECJE, PEMFKELGDOC NMNFLDLGCFK)
	{
		MJFJBPIEGOF mJFJBPIEGOF = new MJFJBPIEGOF();
		DarKovAoiRuntimeConfig darKovAoiRuntimeConfig = LJLMABMBDMF();
		if (darKovAoiRuntimeConfig != null)
		{
			darKovAoiRuntimeConfig.KJJDCAEPAGF(mJFJBPIEGOF);
		}
		else if (NMNFLDLGCFK.IAJIFMLFDGJ is HNMKEGCNEHI hNMKEGCNEHI)
		{
			mJFJBPIEGOF.FBJLCNAPONH = hNMKEGCNEHI.MKMJIDOGDKI.FBJLCNAPONH;
			mJFJBPIEGOF.EDNNONALEPI = hNMKEGCNEHI.MKMJIDOGDKI.EDNNONALEPI;
			mJFJBPIEGOF.CPHHKHNIKEB = hNMKEGCNEHI.MKMJIDOGDKI.CPHHKHNIKEB;
			mJFJBPIEGOF.DFNGLKLCKGE = hNMKEGCNEHI.MKMJIDOGDKI.DFNGLKLCKGE;
		}
		IFGLOALKJAM(HFEEGBHECJE, mJFJBPIEGOF.FBJLCNAPONH, FullColor);
		IFGLOALKJAM(HFEEGBHECJE, mJFJBPIEGOF.EDNNONALEPI, LiteColor);
		IFGLOALKJAM(HFEEGBHECJE, mJFJBPIEGOF.CPHHKHNIKEB, DormantColor);
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Invalid branch target*/;
	}

	private void GLBMIPDLADA()
	{
		DarKovAoiRuntimeConfig darKovAoiRuntimeConfig = LJLMABMBDMF();
		HNMKEGCNEHI hNMKEGCNEHI = JOKIFFFNFEJ();
		if (darKovAoiRuntimeConfig != null)
		{
			FullRange = darKovAoiRuntimeConfig.FBJLCNAPONH;
			LiteRange = darKovAoiRuntimeConfig.EDNNONALEPI;
			DormantRange = darKovAoiRuntimeConfig.CPHHKHNIKEB;
			UnloadDelaySeconds = darKovAoiRuntimeConfig.EMFEKCFLMPF;
		}
		else if (hNMKEGCNEHI != null)
		{
			FullRange = hNMKEGCNEHI.MKMJIDOGDKI.FBJLCNAPONH;
			LiteRange = hNMKEGCNEHI.MKMJIDOGDKI.EDNNONALEPI;
			DormantRange = hNMKEGCNEHI.MKMJIDOGDKI.CPHHKHNIKEB;
			UnloadDelaySeconds = hNMKEGCNEHI.EMFEKCFLMPF;
		}
	}

	private void OGIJAIEMGMB()
	{
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>();
		if (pEMFKELGDOC == null)
		{
			return;
		}
		pEMFKELGDOC.DHFOHMJPLPN(AHMHOJEJPMG);
		for (int i = 0; i < AHMHOJEJPMG.Count; i++)
		{
			CCGPGODDNDF cCGPGODDNDF = AHMHOJEJPMG.get_Item(i);
			if (cCGPGODDNDF != null)
			{
				pEMFKELGDOC.OKHBHKBMEPP(cCGPGODDNDF.DECAHODEMEC, MPLEOLFOPPE.ForcedRefresh);
			}
		}
		AHMHOJEJPMG.Clear();
	}

	private DarKovAoiRuntimeConfig LJLMABMBDMF()
	{
		return DarKovAoiRuntimeConfig.JIDMBPOKILI();
	}

	private void IFGLOALKJAM(Vector3 OEKBDIEELED, float KKLLNAOJDIL, Color DEMILDDLMBN)
	{
		if (!(KKLLNAOJDIL <= 0f))
		{
			int num = Mathf.Max(12, CircleSegments);
			Color color = Gizmos.color;
			Gizmos.color = DEMILDDLMBN;
			Vector3 vector = OEKBDIEELED + new Vector3(KKLLNAOJDIL, 0f, 0f);
			for (int i = 1; i <= num; i++)
			{
				float f = (float)i / (float)num * (float)Math.PI * 2f;
				Vector3 vector2 = OEKBDIEELED + new Vector3(Mathf.Cos(f) * KKLLNAOJDIL, 0f, Mathf.Sin(f) * KKLLNAOJDIL);
				Gizmos.DrawLine(vector, vector2);
				vector = vector2;
			}
			Gizmos.color = color;
		}
	}

	private HNMKEGCNEHI JOKIFFFNFEJ()
	{
		return PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.IAJIFMLFDGJ as HNMKEGCNEHI;
	}

	private void OnDrawGizmos()
	{
		if (!GJGPDDAFGEK.JKLDDACAEPH() || !DEDNLKENKCC.INIHKDOFMLL())
		{
			return;
		}
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>();
		Vector3 hFEEGBHECJE = DEDNLKENKCC.HDEDEAJPANJ();
		if (EnableVisualization)
		{
			IOLMCMOFMLG(hFEEGBHECJE);
			if (pEMFKELGDOC != null)
			{
				if (DrawBands)
				{
					EOLADKIOBDA(hFEEGBHECJE, pEMFKELGDOC);
				}
				if (DrawObjects)
				{
					ADOIIELNBOC(hFEEGBHECJE, pEMFKELGDOC);
				}
			}
		}
		if (DrawMoverPaths)
		{
			PMOPOAMOAHO.KKEFBKJAOGA<PAPAPGHMFAH>()?.OGFPJBNCIJC(MoverPointColor, MoverPathColor, DrawMoverLabels, LabelHeight);
		}
		if (EnableColliderVisualization)
		{
			IKPCOPDICHK(hFEEGBHECJE, pEMFKELGDOC);
		}
	}

	private void IKPCOPDICHK(Vector3 HFEEGBHECJE, PEMFKELGDOC NMNFLDLGCFK)
	{
		LEPKCPEDLNM lEPKCPEDLNM = NMNFLDLGCFK?.BBPODMIFKOJ;
		if (lEPKCPEDLNM == null || !lEPKCPEDLNM.HKIAHPPIIPP)
		{
			return;
		}
		float num = NMNFLDLGCFK.LIPGHHJOPIF();
		float num2 = num * num;
		if (DrawColliderActivationRadius)
		{
			IFGLOALKJAM(HFEEGBHECJE, num, ColliderRadiusColor);
		}
		if (!DrawActiveColliders)
		{
			return;
		}
		lEPKCPEDLNM.IDPNLNHIJEK(MIABFJKMDKM);
		BIKONHMIHHB.Clear();
		for (int i = 0; i < MIABFJKMDKM.Count; i++)
		{
			float[] d = MIABFJKMDKM.get_Item(i).d;
			float num3 = d[0];
			float y = d[1];
			float num4 = d[2];
			float num5 = num3 - HFEEGBHECJE.x;
			float num6 = num4 - HFEEGBHECJE.z;
			if (!(num5 * num5 + num6 * num6 > num2))
			{
				float num7 = d[3];
				float num8 = d[4];
				float num9 = d[5];
				float num10 = d[6];
				float num11 = num7 * num7 + num8 * num8 + num9 * num9 + num10 * num10;
				if (!(num11 < 1E-10f))
				{
					float num12 = 1f / Mathf.Sqrt(num11);
					num7 *= num12;
					num8 *= num12;
					num9 *= num12;
					num10 *= num12;
					float num13 = d[7] * 0.5f;
					float num14 = d[8] * 0.5f;
					float num15 = d[9] * 0.5f;
					float num16 = num7 * 2f;
					float num17 = num8 * 2f;
					float num18 = num9 * 2f;
					float num19 = num7 * num16;
					float num20 = num8 * num17;
					float num21 = num9 * num18;
					float num22 = num7 * num17;
					float num23 = num7 * num18;
					float num24 = num8 * num18;
					float num25 = num10 * num16;
					float num26 = num10 * num17;
					float num27 = num10 * num18;
					Vector3 vector = new Vector3((1f - num20 - num21) * num13, (num22 + num27) * num13, (num23 - num26) * num13);
					Vector3 vector2 = new Vector3((num22 - num27) * num14, (1f - num19 - num21) * num14, (num24 + num25) * num14);
					Vector3 vector3 = new Vector3((num23 + num26) * num15, (num24 - num25) * num15, (1f - num19 - num20) * num15);
					Vector3 vector4 = new Vector3(num3, y, num4);
					Vector3 item = vector4 - vector - vector2 - vector3;
					Vector3 item2 = vector4 + vector - vector2 - vector3;
					Vector3 item3 = vector4 + vector - vector2 + vector3;
					Vector3 item4 = vector4 - vector - vector2 + vector3;
					Vector3 item5 = vector4 - vector + vector2 - vector3;
					Vector3 item6 = vector4 + vector + vector2 - vector3;
					Vector3 item7 = vector4 + vector + vector2 + vector3;
					Vector3 item8 = vector4 - vector + vector2 + vector3;
					List<Vector3> bIKONHMIHHB = BIKONHMIHHB;
					bIKONHMIHHB.Add(item);
					bIKONHMIHHB.Add(item2);
					bIKONHMIHHB.Add(item2);
					bIKONHMIHHB.Add(item3);
					bIKONHMIHHB.Add(item3);
					bIKONHMIHHB.Add(item4);
					bIKONHMIHHB.Add(item4);
					bIKONHMIHHB.Add(item);
					bIKONHMIHHB.Add(item5);
					bIKONHMIHHB.Add(item6);
					bIKONHMIHHB.Add(item6);
					bIKONHMIHHB.Add(item7);
					bIKONHMIHHB.Add(item7);
					bIKONHMIHHB.Add(item8);
					bIKONHMIHHB.Add(item8);
					bIKONHMIHHB.Add(item5);
					bIKONHMIHHB.Add(item);
					bIKONHMIHHB.Add(item5);
					bIKONHMIHHB.Add(item2);
					bIKONHMIHHB.Add(item6);
					bIKONHMIHHB.Add(item3);
					bIKONHMIHHB.Add(item7);
					bIKONHMIHHB.Add(item4);
					bIKONHMIHHB.Add(item8);
				}
			}
		}
		MIABFJKMDKM.Clear();
	}

	public override string NFOHNMBCPAM()
	{
		return "AOI可视化";
	}

	private void ADOIIELNBOC(Vector3 HFEEGBHECJE, PEMFKELGDOC NMNFLDLGCFK)
	{
		NMNFLDLGCFK.DHFOHMJPLPN(AHMHOJEJPMG);
		for (int i = 0; i < AHMHOJEJPMG.Count; i++)
		{
			CCGPGODDNDF cCGPGODDNDF = AHMHOJEJPMG.get_Item(i);
			if (cCGPGODDNDF != null)
			{
				Vector3 vector = cCGPGODDNDF.BMPKMJAHGJB;
				Color color = IGDNCEDOALG(cCGPGODDNDF.LNIBOOHEIAD);
				Color color2 = Gizmos.color;
				Gizmos.color = color;
				Gizmos.DrawSphere(vector + Vector3.up * 0.2f, ObjectMarkerRadius);
				if (DrawLinksToObserver)
				{
					Gizmos.DrawLine(HFEEGBHECJE, vector);
				}
				Gizmos.color = color2;
				if (cCGPGODDNDF.JMAAMDIDFCM > 0f)
				{
					IFGLOALKJAM(vector, cCGPGODDNDF.JMAAMDIDFCM, color);
				}
			}
		}
		AHMHOJEJPMG.Clear();
	}

	private void FHFPDOEHGDH()
	{
		DarKovAoiRuntimeConfig darKovAoiRuntimeConfig = LJLMABMBDMF();
		if (!(darKovAoiRuntimeConfig == null))
		{
			darKovAoiRuntimeConfig.EAILBJDEDHG(FullRange, LiteRange, DormantRange, UnloadDelaySeconds);
			JOKIFFFNFEJ()?.KLHHFDOJGCH();
			OGIJAIEMGMB();
		}
	}

	private unsafe static Quaternion CHEKMALMLPE(Quaternion HFPNIAIPPMH)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_0047: Invalid comparison between Unknown and Obj
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and F8
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and F8
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I8
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0057->IL0057: Incompatible stack heights: 0 vs 1
		//IL_000c->IL004a: Incompatible stack heights: 0 vs 1
		//IL_004d->IL004d: Incompatible stack heights: 3 vs 0
		//IL_0052->IL0052: Incompatible stack heights: 1 vs 0
		//IL_0015->IL005f: Incompatible stack heights: 0 vs 1
		//IL_0019->IL0057: Incompatible stack heights: 0 vs 1
		//IL_0021->IL005f: Incompatible stack heights: 0 vs 1
		//IL_006f->IL006f: Incompatible stack heights: 1 vs 0
		sbyte b;
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(sbyte*)(nint)(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
			{
				if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
				{
					goto IL_0052;
				}
				if (!((double)/*Error near IL_000c: Stack underflow*/ < *(double*)(nint)(/*Error near IL_0009: Stack underflow*/ * /*Error near IL_0009: Stack underflow*/)))
				{
					if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/<< (int)/*Error near IL_000d: Stack underflow*/)
					{
						if ((int)/*Error near IL_0013: Stack underflow*/ < (int)(*(sbyte*)(int)(*(byte*)(nint)/*Error near IL_0010: Stack underflow*/)))
						{
							if (/*Error near IL_0051: Stack underflow*/ > /*Error near IL_0051: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							_ = /*Error near IL_0052: Stack underflow*/>> (int)/*Error near IL_0052: Stack underflow*/;
							goto IL_0052;
						}
						if (/*Error near IL_0015: Stack underflow*/ > /*Error near IL_0015: Stack underflow*/)
						{
							if ((double)/*Error near IL_0019: Stack underflow*/ < *(double*)(int)(*(byte*)(nint)/*Error near IL_0016: Stack underflow*/))
							{
								goto IL_0057;
							}
							if ((long)/*Error near IL_001d: Stack underflow*/ < (long)(/*Error near IL_001a: Stack underflow*/ << (int)/*Error near IL_001a: Stack underflow*/))
							{
								if (/*Error near IL_006b: Stack underflow*/ < /*Error near IL_006b: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								if ((int)/*Error near IL_0070: Stack underflow*/ != 0)
								{
									/*Error: Invalid branch target*/;
								}
								if (/*Error near IL_0075: Stack underflow*/ > /*Error near IL_0075: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								if (/*Error near IL_0078: Stack underflow*/ > /*Error near IL_0076: Stack underflow*/* /*Error near IL_0076: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								/*Error near IL_0078: Read out of bounds.*/;
							}
							if ((int)/*Error near IL_0021: Stack underflow*/ > (int)(*(ushort*)(int)(*(ushort*)(nint)/*Error near IL_001e: Stack underflow*/)))
							{
								if (/*Error near IL_0023: Stack underflow*/ == /*Error near IL_0023: Stack underflow*/)
								{
									if (/*Error near IL_0028: Stack underflow*/ != /*Error near IL_0028: Stack underflow*/)
									{
										/*Error: Invalid branch target*/;
									}
									if ((int)/*Error near IL_002b: Stack underflow*/ <= (int)(short)/*Error near IL_0029: Stack underflow*/)
									{
										switch ((int)/*Error near IL_0079: Stack underflow*/)
										{
										default:
											/*Error: End of method reached without returning.*/;
										case 0:
											/*Error: Invalid branch target*/;
										case 1:
											/*Error: Invalid branch target*/;
										case 2:
											/*Error: Invalid branch target*/;
										case 3:
											/*Error: Invalid branch target*/;
										case 4:
											/*Error: Invalid branch target*/;
										case 5:
											/*Error: Invalid branch target*/;
										case 6:
											/*Error: Invalid branch target*/;
										case 7:
											/*Error: Invalid branch target*/;
										case 8:
											/*Error: Invalid branch target*/;
										case 9:
											/*Error: Invalid branch target*/;
										case 10:
											/*Error: Invalid branch target*/;
										case 11:
											/*Error: Invalid branch target*/;
										case 12:
											/*Error: Invalid branch target*/;
										case 13:
											/*Error: Invalid branch target*/;
										case 14:
											/*Error: Invalid branch target*/;
										case 15:
											/*Error: Invalid branch target*/;
										case 16:
											/*Error: Invalid branch target*/;
										case 17:
											/*Error: Invalid branch target*/;
										}
									}
									_ = *(int*)(nint)/*Error near IL_006f: Stack underflow*/;
								}
								if (/*Error near IL_0071: Stack underflow*/ <= /*Error near IL_0071: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								if (/*Error near IL_0073: Stack underflow*/ <= /*Error near IL_0073: Stack underflow*/)
								{
									/*Error: Invalid branch target*/;
								}
								_ = *(byte*)(nint)/*Error near IL_0074: Stack underflow*/;
								/*Error near IL_0074: Unknown opcode: 0xE6*/;
							}
						}
					}
					else
					{
						if (/*Error near IL_005d: Stack underflow*/ > /*Error near IL_005b: Stack underflow*/<< (int)/*Error near IL_005b: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						b = *(sbyte*)(int)(*(byte*)(nint)/*Error near IL_005e: Stack underflow*/);
					}
					goto IL_005f;
				}
			}
			else
			{
				if (/*Error near IL_0044: Stack underflow*/ != /*Error near IL_0044: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0046: Stack underflow*/ < /*Error near IL_0046: Stack underflow*/)
				{
					if (/*Error near IL_0065: Stack underflow*/ > /*Error near IL_0065: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(int*)(*(sbyte*)(nint)/*Error near IL_0066: Stack underflow*/);
					/*Error near IL_0067: Invalid branch target*/;
				}
				if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0049: Stack underflow*/) >= Unsafe.As<@null, UIntPtr>(ref null))
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (int)/*Error near IL_004a: Stack underflow*/;
				}
			}
			/*Error near IL_004a: ldarg 49 (out-of-bounds)*/;
			_ = 6;
		}
		if (/*Error near IL_0050: Stack underflow*/ > /*Error near IL_004d: ldarg 2 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0055: Stack underflow*/ > /*Error near IL_0055: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		ushort num = *(ushort*)(nint)(/*Error near IL_0056: Stack underflow*/ / /*Error near IL_0056: Stack underflow*/);
		goto IL_0057;
		IL_0052:
		if (/*Error near IL_0057: Stack underflow*/ >= /*Error near IL_0057: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0057;
		IL_005f:
		if ((int)/*Error near IL_0061: Stack underflow*/ < (int)b)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0063: Stack underflow*/ != /*Error near IL_0063: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0065: Stack underflow*/ > /*Error near IL_0065: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(*(sbyte*)(nint)/*Error near IL_0066: Stack underflow*/);
		/*Error near IL_0067: Invalid branch target*/;
		IL_0057:
		if ((int)/*Error near IL_0059: Stack underflow*/ <= (int)num)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_005b: Stack underflow*/ != /*Error near IL_005b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_005d: Stack underflow*/ > /*Error near IL_005d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		b = *(sbyte*)(int)(*(byte*)(nint)/*Error near IL_005e: Stack underflow*/);
		goto IL_005f;
	}

	private static string KDMHAOAPAJD(CCGPGODDNDF NANICIJNHKA, DEADNLFFIOM HLABJKKJEDK, float MEEPBPJJGMN)
	{
		return $"{NANICIJNHKA.FEEBKCEFLHH}  ID:{HLABJKKJEDK.DECAHODEMEC}\n" + $"{NANICIJNHKA.LNIBOOHEIAD} | {MEEPBPJJGMN:F1}m\n" + $"Server:{HLABJKKJEDK.EJNJEKKMDMC} State:{HLABJKKJEDK.BFNMHCFDELN}\n" + $"Spawned:{HLABJKKJEDK.ODAEEKNENEM} Alive:{HLABJKKJEDK.IGIGMFBACPM} Dead:{HLABJKKJEDK.LADOMFNPHAO}\n" + $"Consumed:{HLABJKKJEDK.DIDKOHGHABA} Destroyed:{HLABJKKJEDK.MKLKIMEMKAM}" + ((NANICIJNHKA.JMAAMDIDFCM > 0f) ? $"\nExtent:{NANICIJNHKA.JMAAMDIDFCM:F1}m Edge:{Mathf.Max(0f, MEEPBPJJGMN - NANICIJNHKA.JMAAMDIDFCM):F1}m" : string.Empty);
	}

	private void PGCKGFCJHMG()
	{
		LEPKCPEDLNM lEPKCPEDLNM = LILHNEJIIPL();
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>();
		if (lEPKCPEDLNM != null && pEMFKELGDOC != null)
		{
			lEPKCPEDLNM.NMCIOCDOHJC(pEMFKELGDOC.LIPGHHJOPIF());
		}
	}

	private void FGAELNJLCPN()
	{
		FullRange = 25f;
		LiteRange = 55f;
		DormantRange = 100f;
		UnloadDelaySeconds = 2f;
		FHFPDOEHGDH();
	}

	private void IOLMCMOFMLG(Vector3 HFEEGBHECJE)
	{
		Color color = Gizmos.color;
		Gizmos.color = ObserverColor;
		Gizmos.DrawSphere(HFEEGBHECJE, ObserverMarkerRadius);
		Gizmos.DrawLine(HFEEGBHECJE, HFEEGBHECJE + DEDNLKENKCC.IDIIFGMPABP().normalized * 2f);
		Gizmos.color = color;
	}
}
