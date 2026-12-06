using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Spine.Unity;
using UnityEngine;

public class FreeStickerWall : MonoBehaviour
{
	private struct IJJPJGJPPBJ
	{
		public OCBCMFOBANC NPKGGGHLCMF;

		public OCBCMFOBANC JPJDKCENFOM;

		public bool PGKMLMFDAHM;
	}

	private sealed class HJJDNAJMFMA
	{
		private const int BAHBAFFEEPI = 256;

		private const int JJIJAPGOMED = 100000000;

		private const int HFMOOIFGAEL = 4096;

		private const float DCPLHIDCJHJ = 0.001f;

		private readonly FreeStickerWall EHMKFMIJBOA;

		private readonly JPFGGEFGCEG OJJGINDBBGO;

		private readonly float KLKFDOIGEPM;

		private readonly OCBCMFOBANC IKHLMFFFDNL;

		private readonly OCBCMFOBANC EDMDDGHICKN;

		private readonly List<IJJPJGJPPBJ> GFCEDKLOBFP = new List<IJJPJGJPPBJ>();

		private readonly Dictionary<(int x, int y), List<int>> DKFIOGEGPGO = new Dictionary<(int, int), List<int>>();

		private readonly List<int> APMJMKICNFO = new List<int>();

		private readonly float EEKJDMBFNGK;

		private readonly int[] EIIEDMPLDAC;

		private int NOAPJECHFFD;

		private readonly Dictionary<Vector2, bool> JCEDDEIEKCL = new Dictionary<Vector2, bool>();

		private readonly List<OCBCMFOBANC> KAPAFICLGAN = new List<OCBCMFOBANC>();

		public readonly List<OCBCMFOBANC> BHELNKPCMGF = new List<OCBCMFOBANC>();

		public readonly Func<Vector2, bool> KHDOHAOPMGH;

		public readonly Func<Vector2, bool> JHLGMLFOHDM;

		public bool BGDNCMOGHOA(OCBCMFOBANC IHOHJAFLLBB, OCBCMFOBANC AIDNDBJEMIK)
		{
			if (!PDINKPHKDGH(IHOHJAFLLBB, AIDNDBJEMIK, out var MDANKFBCFDK, out var KJAICMGBEOB, out var KOKKONFAHHP, out var CFNDFBIBMJE))
			{
				for (int i = 0; i < GFCEDKLOBFP.Count; i++)
				{
					if (IGGEBPGCEDO(i, IHOHJAFLLBB, AIDNDBJEMIK))
					{
						return true;
					}
				}
				return false;
			}
			if (NOAPJECHFFD == int.MaxValue)
			{
				Array.Clear(EIIEDMPLDAC, 0, EIIEDMPLDAC.Length);
				NOAPJECHFFD = 0;
			}
			NOAPJECHFFD++;
			foreach (int item in APMJMKICNFO)
			{
				if (IGGEBPGCEDO(item, IHOHJAFLLBB, AIDNDBJEMIK))
				{
					return true;
				}
			}
			for (int j = MDANKFBCFDK; j <= KOKKONFAHHP; j++)
			{
				for (int k = KJAICMGBEOB; k <= CFNDFBIBMJE; k++)
				{
					if (!DKFIOGEGPGO.TryGetValue((j, k), out var value))
					{
						continue;
					}
					foreach (int item2 in value)
					{
						if (EIIEDMPLDAC[item2] != NOAPJECHFFD)
						{
							EIIEDMPLDAC[item2] = NOAPJECHFFD;
							if (IGGEBPGCEDO(item2, IHOHJAFLLBB, AIDNDBJEMIK))
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		private bool IGGEBPGCEDO(int JFDBEBMJNEE, OCBCMFOBANC IHOHJAFLLBB, OCBCMFOBANC AIDNDBJEMIK)
		{
			IJJPJGJPPBJ iJJPJGJPPBJ = GFCEDKLOBFP.get_Item(JFDBEBMJNEE);
			if (!HDPDHEEPPCE.IGGEBPGCEDO(IHOHJAFLLBB, iJJPJGJPPBJ.NPKGGGHLCMF))
			{
				if (iJJPJGJPPBJ.PGKMLMFDAHM)
				{
					return HDPDHEEPPCE.IGGEBPGCEDO(AIDNDBJEMIK, iJJPJGJPPBJ.JPJDKCENFOM);
				}
				return false;
			}
			return true;
		}

		private bool DHGABLNHNPM(Vector2 OPADFCOKLIM)
		{
			Vector2 PLDNADKNAIA;
			return HDPDHEEPPCE.DHDKHEFJBMC(OPADFCOKLIM, KHDOHAOPMGH, out PLDNADKNAIA);
		}

		private bool PDINKPHKDGH(OCBCMFOBANC IHOHJAFLLBB, OCBCMFOBANC AIDNDBJEMIK, out int MDANKFBCFDK, out int KJAICMGBEOB, out int KOKKONFAHHP, out int CFNDFBIBMJE)
		{
			MDANKFBCFDK = (KJAICMGBEOB = (KOKKONFAHHP = (CFNDFBIBMJE = 0)));
			Vector2 vector = Vector2.Min(IHOHJAFLLBB.LLNFIDOBHCG - IHOHJAFLLBB.DPMEPAOLEDB, AIDNDBJEMIK.LLNFIDOBHCG - AIDNDBJEMIK.DPMEPAOLEDB) / EEKJDMBFNGK;
			Vector2 vector2 = Vector2.Max(IHOHJAFLLBB.LLNFIDOBHCG + IHOHJAFLLBB.DPMEPAOLEDB, AIDNDBJEMIK.LLNFIDOBHCG + AIDNDBJEMIK.DPMEPAOLEDB) / EEKJDMBFNGK;
			if (!HDPDHEEPPCE.KHJMECKLPGG(vector.x) || !HDPDHEEPPCE.KHJMECKLPGG(vector.y) || !HDPDHEEPPCE.KHJMECKLPGG(vector2.x) || !HDPDHEEPPCE.KHJMECKLPGG(vector2.y) || Mathf.Abs(vector.x) > 100000000f || Mathf.Abs(vector.y) > 100000000f || Mathf.Abs(vector2.x) > 100000000f || Mathf.Abs(vector2.y) > 100000000f)
			{
				return false;
			}
			MDANKFBCFDK = Mathf.FloorToInt(vector.x);
			KJAICMGBEOB = Mathf.FloorToInt(vector.y);
			KOKKONFAHHP = Mathf.FloorToInt(vector2.x);
			CFNDFBIBMJE = Mathf.FloorToInt(vector2.y);
			if (KOKKONFAHHP >= MDANKFBCFDK && CFNDFBIBMJE >= KJAICMGBEOB)
			{
				return (long)(KOKKONFAHHP - MDANKFBCFDK + 1) * (long)(CFNDFBIBMJE - KJAICMGBEOB + 1) <= 256;
			}
			return false;
		}

		public OCBCMFOBANC ADIOIBENKHD(Vector2 OPADFCOKLIM)
		{
			OCBCMFOBANC eDMDDGHICKN = EDMDDGHICKN;
			eDMDDGHICKN.LLNFIDOBHCG += OPADFCOKLIM;
			return eDMDDGHICKN;
		}

		public HJJDNAJMFMA(FreeStickerWall JDEPGPMNDLF, JPFGGEFGCEG OIAPNLFMIFI)
		{
			EHMKFMIJBOA = JDEPGPMNDLF;
			OJJGINDBBGO = OIAPNLFMIFI;
			KLKFDOIGEPM = OIAPNLFMIFI.MDOEPDEILIN.rotation;
			IKHLMFFFDNL = OIAPNLFMIFI.LJKPONAPCDD(Vector2.zero, KLKFDOIGEPM, OIAPNLFMIFI.MDOEPDEILIN.mirror);
			EDMDDGHICKN = OIAPNLFMIFI.LJKPONAPCDD(Vector2.zero, NAIBJLBFKPI(KLKFDOIGEPM), OIAPNLFMIFI.MDOEPDEILIN.mirror);
			foreach (JPFGGEFGCEG item2 in JDEPGPMNDLF.Items)
			{
				if (item2 == OIAPNLFMIFI)
				{
					continue;
				}
				if (item2.CMGJMNLMCPC)
				{
					BHELNKPCMGF.Add(item2.OIIJCLGOLKF);
				}
				if (item2.CMGJMNLMCPC || (!(item2.MFAEDABLJDB == null) && item2.MFAEDABLJDB.gameObject.activeSelf))
				{
					IJJPJGJPPBJ item = new IJJPJGJPPBJ
					{
						NPKGGGHLCMF = item2.OIIJCLGOLKF
					};
					item.PGKMLMFDAHM = KOJMCGCKGAJ(item2.MDOEPDEILIN.localPosition, item2.MDOEPDEILIN.rotation, item2.MDOEPDEILIN.mirror, out var CGEDGHJHMLP, out var JOEDLJNLCOB);
					if (item.PGKMLMFDAHM)
					{
						item.JPJDKCENFOM = item2.LJKPONAPCDD(CGEDGHJHMLP, JOEDLJNLCOB, item2.MDOEPDEILIN.mirror);
					}
					GFCEDKLOBFP.Add(item);
				}
			}
			List<float> list = new List<float>();
			foreach (IJJPJGJPPBJ item3 in GFCEDKLOBFP)
			{
				float num = Mathf.Max(item3.NPKGGGHLCMF.DPMEPAOLEDB.x, item3.NPKGGGHLCMF.DPMEPAOLEDB.y) * 2f;
				if (HDPDHEEPPCE.KHJMECKLPGG(num) && num > 0f)
				{
					list.Add(num);
				}
			}
			list.Sort();
			EEKJDMBFNGK = ((list.Count == 0) ? 1f : Mathf.Max(0.001f, list.get_Item(list.Count / 2)));
			EIIEDMPLDAC = new int[GFCEDKLOBFP.Count];
			for (int i = 0; i < GFCEDKLOBFP.Count; i++)
			{
				IJJPJGJPPBJ iJJPJGJPPBJ = GFCEDKLOBFP.get_Item(i);
				if (!PDINKPHKDGH(iJJPJGJPPBJ.NPKGGGHLCMF, iJJPJGJPPBJ.PGKMLMFDAHM ? iJJPJGJPPBJ.JPJDKCENFOM : iJJPJGJPPBJ.NPKGGGHLCMF, out var MDANKFBCFDK, out var KJAICMGBEOB, out var KOKKONFAHHP, out var CFNDFBIBMJE))
				{
					APMJMKICNFO.Add(i);
					continue;
				}
				for (int j = MDANKFBCFDK; j <= KOKKONFAHHP; j++)
				{
					for (int k = KJAICMGBEOB; k <= CFNDFBIBMJE; k++)
					{
						if (!DKFIOGEGPGO.TryGetValue((j, k), out var value))
						{
							value = new List<int>();
							DKFIOGEGPGO.Add((j, k), value);
						}
						value.Add(i);
					}
				}
			}
			KHDOHAOPMGH = AFFJPPPMDLD;
			JHLGMLFOHDM = DHGABLNHNPM;
		}

		public OCBCMFOBANC LJKPONAPCDD(Vector2 OPADFCOKLIM)
		{
			OCBCMFOBANC iKHLMFFFDNL = IKHLMFFFDNL;
			iKHLMFFFDNL.LLNFIDOBHCG += OPADFCOKLIM;
			return iKHLMFFFDNL;
		}

		public IList<OCBCMFOBANC> BKJFPMGIEFJ(OCBCMFOBANC DPDOBDFHAAO, float FFJNBOFAEKN)
		{
			KAPAFICLGAN.Clear();
			foreach (OCBCMFOBANC item in BHELNKPCMGF)
			{
				if (DPDOBDFHAAO.HFMEINEPBBE == COAFAECBGHI.Aabb && item.HFMEINEPBBE == COAFAECBGHI.Aabb)
				{
					KAPAFICLGAN.Add(item);
					continue;
				}
				float f;
				if (DPDOBDFHAAO.HFMEINEPBBE == COAFAECBGHI.Circle && item.HFMEINEPBBE == COAFAECBGHI.Circle)
				{
					float magnitude = (DPDOBDFHAAO.LLNFIDOBHCG - item.LLNFIDOBHCG).magnitude;
					f = Mathf.Min(Mathf.Abs(DPDOBDFHAAO.EAEOCKOMKAO + item.EAEOCKOMKAO - magnitude), Mathf.Abs(magnitude - DPDOBDFHAAO.EAEOCKOMKAO - item.EAEOCKOMKAO));
				}
				else
				{
					OCBCMFOBANC oCBCMFOBANC = ((DPDOBDFHAAO.HFMEINEPBBE == COAFAECBGHI.Circle) ? DPDOBDFHAAO : item);
					Rect rect = ((DPDOBDFHAAO.HFMEINEPBBE == COAFAECBGHI.Aabb) ? DPDOBDFHAAO : item).KLHFEKGGHDN;
					Vector2 vector = new Vector2(Mathf.Clamp(oCBCMFOBANC.LLNFIDOBHCG.x, rect.xMin, rect.xMax), Mathf.Clamp(oCBCMFOBANC.LLNFIDOBHCG.y, rect.yMin, rect.yMax));
					f = oCBCMFOBANC.EAEOCKOMKAO - (oCBCMFOBANC.LLNFIDOBHCG - vector).magnitude;
				}
				if (Mathf.Abs(f) <= FFJNBOFAEKN)
				{
					KAPAFICLGAN.Add(item);
				}
			}
			return KAPAFICLGAN;
		}

		private bool AFFJPPPMDLD(Vector2 OPADFCOKLIM)
		{
			if (JCEDDEIEKCL.TryGetValue(OPADFCOKLIM, out var value))
			{
				return value;
			}
			value = EHMKFMIJBOA.JENIGPMEODA(OJJGINDBBGO, OPADFCOKLIM, KLKFDOIGEPM, OJJGINDBBGO.MDOEPDEILIN.mirror, this) == null;
			if (JCEDDEIEKCL.Count < 4096)
			{
				JCEDDEIEKCL.Add(OPADFCOKLIM, value);
			}
			return value;
		}
	}

	public class JPFGGEFGCEG
	{
		public StickerClickDragItem MFAEDABLJDB;

		public FreeStickerPlacement MDOEPDEILIN;

		public COAFAECBGHI HFMEINEPBBE;

		public Vector3 DEBKMNALCHL;

		public Vector2 ADFJIOPPCGK;

		public Vector2 AMKGLIJKAMN;

		public float EAEOCKOMKAO;

		public float NKHJDBBCCPL;

		public int GCBFCGLEPFJ;

		public bool CMGJMNLMCPC;

		public GameObject JJIPNCPLCCK;

		public List<Transform> OMAMFKAPGKK;

		private Renderer[] BKALDFGNOGO;

		public Renderer[] KOGDDPLFAPL
		{
			get
			{
				if (BKALDFGNOGO == null)
				{
					BKALDFGNOGO = MFAEDABLJDB.GetComponentsInChildren<Renderer>(includeInactive: true);
				}
				return BKALDFGNOGO;
			}
		}

		public OCBCMFOBANC OIIJCLGOLKF => LJKPONAPCDD(MDOEPDEILIN.localPosition, MDOEPDEILIN.rotation, MDOEPDEILIN.mirror);

		public OCBCMFOBANC LJKPONAPCDD(Vector2 OPADFCOKLIM, float DHGMFPJDFNG, bool ONNHDJNINMJ)
		{
			return HDPDHEEPPCE.OIIJCLGOLKF(HFMEINEPBBE, OPADFCOKLIM, DHGMFPJDFNG, ONNHDJNINMJ, ADFJIOPPCGK, AMKGLIJKAMN, EAEOCKOMKAO);
		}

		public void HFHGKAPFEOA()
		{
			BKALDFGNOGO = null;
		}

		public void KHHAIAPMDAF()
		{
			MFAEDABLJDB.transform.localPosition = new Vector3(MDOEPDEILIN.localPosition.x, MDOEPDEILIN.localPosition.y, NKHJDBBCCPL);
			MFAEDABLJDB.transform.localRotation = Quaternion.Euler(0f, 0f, MDOEPDEILIN.rotation);
			MFAEDABLJDB.transform.localScale = new Vector3(MDOEPDEILIN.mirror ? (0f - DEBKMNALCHL.x) : DEBKMNALCHL.x, DEBKMNALCHL.y, DEBKMNALCHL.z);
			foreach (Transform item in OMAMFKAPGKK)
			{
				item.rotation = Quaternion.identity;
			}
		}

		public JPFGGEFGCEG()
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

	private sealed class HIDKKCNLMNA : IDisposable
	{
		private readonly List<JPFGGEFGCEG> LMONCBPPNJA;

		private readonly Dictionary<Renderer, CGMPBHGGADB> EOMPBDADOKH = new Dictionary<Renderer, CGMPBHGGADB>();

		public HIDKKCNLMNA(List<JPFGGEFGCEG> FJCKKPPFOEF)
		{
			LMONCBPPNJA = FJCKKPPFOEF;
			foreach (JPFGGEFGCEG item in LMONCBPPNJA)
			{
				item.MFAEDABLJDB.OJGBGBJAKBO += JGDCEJOIGNL;
			}
			OOBMAFNFHCM();
		}

		private void LMEFOOGPODE()
		{
			foreach (CGMPBHGGADB value in EOMPBDADOKH.Values)
			{
				value.Dispose();
			}
			EOMPBDADOKH.Clear();
		}

		private void OOBMAFNFHCM()
		{
			LMEFOOGPODE();
			KEECMICBDKI(LMONCBPPNJA, null, EOMPBDADOKH);
		}

		public void Dispose()
		{
			foreach (JPFGGEFGCEG item in LMONCBPPNJA)
			{
				if (item.MFAEDABLJDB != null)
				{
					item.MFAEDABLJDB.OJGBGBJAKBO -= JGDCEJOIGNL;
				}
			}
			LMEFOOGPODE();
		}

		private void JGDCEJOIGNL(StickerClickDragItem MPAEEPBKAFK)
		{
			foreach (JPFGGEFGCEG item in LMONCBPPNJA)
			{
				if (item.MFAEDABLJDB == MPAEEPBKAFK)
				{
					item.HFHGKAPFEOA();
				}
			}
			OOBMAFNFHCM();
		}
	}

	private sealed class CGMPBHGGADB : IDisposable
	{
		private readonly Renderer MFKFOFGANOO;

		private readonly SkeletonRenderer FAKEOFIANPK;

		private readonly int OBBICPDEHIK;

		private readonly int IEBDGHPIMOP;

		private readonly int EGFKNPCBIEC;

		private readonly Dictionary<Material, Material> EOCIMPMMHBO = new Dictionary<Material, Material>();

		private readonly Dictionary<Material, Material> GFCOGGCOONL = new Dictionary<Material, Material>();

		private readonly List<Material> IAOGLLPHLGP = new List<Material>();

		private Material[] CPFMCLAGOKB;

		private Material[] EFFNFMPADKI;

		private void MCIGAMJMFMA(SkeletonRenderer ENLMGGLOEFO)
		{
			OHCPCCJEIKG();
		}

		private void OHCPCCJEIKG()
		{
			if (MFKFOFGANOO == null)
			{
				return;
			}
			MFKFOFGANOO.GetSharedMaterials(IAOGLLPHLGP);
			bool flag = EFFNFMPADKI == null || EFFNFMPADKI.Length != IAOGLLPHLGP.Count;
			int num = 0;
			while (!flag && num < IAOGLLPHLGP.Count)
			{
				flag = IAOGLLPHLGP.get_Item(num) != EFFNFMPADKI[num];
				num++;
			}
			MFKFOFGANOO.sortingLayerID = 0;
			MFKFOFGANOO.sortingOrder = 0;
			if (!flag)
			{
				return;
			}
			if (EFFNFMPADKI == null || EFFNFMPADKI.Length != IAOGLLPHLGP.Count)
			{
				CPFMCLAGOKB = new Material[IAOGLLPHLGP.Count];
				EFFNFMPADKI = new Material[IAOGLLPHLGP.Count];
			}
			for (int i = 0; i < IAOGLLPHLGP.Count; i++)
			{
				Material material = IAOGLLPHLGP.get_Item(i);
				CPFMCLAGOKB[i] = null;
				EFFNFMPADKI[i] = null;
				if (!(material == null))
				{
					if (GFCOGGCOONL.TryGetValue(material, out var value))
					{
						material = value;
					}
					CPFMCLAGOKB[i] = material;
					if (!EOCIMPMMHBO.TryGetValue(material, out var value2))
					{
						value2 = new Material(material)
						{
							renderQueue = EGFKNPCBIEC
						};
						EOCIMPMMHBO.Add(material, value2);
						GFCOGGCOONL.Add(value2, material);
					}
					EFFNFMPADKI[i] = value2;
				}
			}
			MFKFOFGANOO.sharedMaterials = EFFNFMPADKI;
		}

		public CGMPBHGGADB(Renderer PIKMELFJMGI, int HKAOAFCKCIP)
		{
			MFKFOFGANOO = PIKMELFJMGI;
			FAKEOFIANPK = PIKMELFJMGI.GetComponent<SkeletonRenderer>();
			OBBICPDEHIK = PIKMELFJMGI.sortingLayerID;
			IEBDGHPIMOP = PIKMELFJMGI.sortingOrder;
			EGFKNPCBIEC = HKAOAFCKCIP;
			OHCPCCJEIKG();
			if (FAKEOFIANPK != null)
			{
				FAKEOFIANPK.OnMeshAndMaterialsUpdated += MCIGAMJMFMA;
			}
		}

		public void Dispose()
		{
			if (FAKEOFIANPK != null)
			{
				FAKEOFIANPK.OnMeshAndMaterialsUpdated -= MCIGAMJMFMA;
			}
			if (MFKFOFGANOO != null)
			{
				MFKFOFGANOO.sharedMaterials = CPFMCLAGOKB;
				MFKFOFGANOO.sortingLayerID = OBBICPDEHIK;
				MFKFOFGANOO.sortingOrder = IEBDGHPIMOP;
			}
			foreach (Material value in EOCIMPMMHBO.Values)
			{
				UnityEngine.Object.Destroy(value);
			}
			EOCIMPMMHBO.Clear();
			GFCOGGCOONL.Clear();
		}
	}

	[CompilerGenerated]
	private sealed class IEIFCHLBJDH
	{
		public FreeStickerWall _003C_003E4__this;

		public JPFGGEFGCEG item;

		public float angle;

		internal bool MIFBCAOMPCO(Vector2 candidate)
		{
			return _003C_003E4__this.AKDGPIDJFHN(item, candidate, angle, item.MDOEPDEILIN.mirror);
		}

		public IEIFCHLBJDH()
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

	[CompilerGenerated]
	private sealed class KNIJFPNMBPB
	{
		public JPFGGEFGCEG selected;

		internal int IBHDFDOJEEK((JPFGGEFGCEG item, int layer, int sorting, int queue, float distance, int index) a, (JPFGGEFGCEG item, int layer, int sorting, int queue, float distance, int index) b)
		{
			if (a.item == selected)
			{
				if (b.item != selected)
				{
					return 1;
				}
				return 0;
			}
			if (b.item == selected)
			{
				return -1;
			}
			int num = a.layer.CompareTo(b.layer);
			if (num == 0)
			{
				num = a.sorting.CompareTo(b.sorting);
			}
			if (num == 0)
			{
				num = a.queue.CompareTo(b.queue);
			}
			if (num == 0)
			{
				num = b.distance.CompareTo(a.distance);
			}
			if (num != 0)
			{
				return num;
			}
			return a.index.CompareTo(b.index);
		}

		public KNIJFPNMBPB()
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

	[CompilerGenerated]
	private sealed class HBEIFILFMIN
	{
		public JPFGGEFGCEG item;

		public HBEIFILFMIN()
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

		internal int GNPGNDKAADO(Renderer a, Renderer b)
		{
			int num = SortingLayer.GetLayerValueFromID(a.sortingLayerID).CompareTo(SortingLayer.GetLayerValueFromID(b.sortingLayerID));
			if (num == 0)
			{
				num = a.sortingOrder.CompareTo(b.sortingOrder);
			}
			if (num == 0)
			{
				num = DHLCBBNKEIC(a).CompareTo(DHLCBBNKEIC(b));
			}
			if (num != 0)
			{
				return num;
			}
			return Array.IndexOf(item.KOGDDPLFAPL, a).CompareTo(Array.IndexOf(item.KOGDDPLFAPL, b));
		}
	}

	[CompilerGenerated]
	private sealed class FCOELHIJKCE
	{
		public FreeStickerWall _003C_003E4__this;

		public JPFGGEFGCEG item;

		public FCOELHIJKCE()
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

		internal bool IGEAABAOKJD(Vector2 p)
		{
			Vector2 CGEDGHJHMLP;
			return _003C_003E4__this.HMCCOLLKFKE(item, p, out CGEDGHJHMLP);
		}
	}

	private FreeStickerLayout FCNEMOKDLMN;

	private readonly Dictionary<(uint config, uint guid, Vector2 position, float angle, bool mirror), int> MLBAGAEBEBA = new Dictionary<(uint, uint, Vector2, float, bool), int>();

	private readonly Dictionary<(uint config, uint guid, Vector2 position, float angle, bool mirror), int> DMLEPNJOPBA = new Dictionary<(uint, uint, Vector2, float, bool), int>();

	private uint GFEHOPGBBAG;

	public float snapThreshold = 0.08f;

	[Min(0.001f)]
	public float editableOutlineWidth = 0.015f;

	[Min(0f)]
	public float editableCornerRadius = 0.08f;

	[CompilerGenerated]
	private Transform EIJPCJIILFC__BackingField;

	[CompilerGenerated]
	private Vector2 HMJKKPIBBJP__BackingField;

	public readonly List<JPFGGEFGCEG> Items = new List<JPFGGEFGCEG>();

	public readonly List<Rect> Bans = new List<Rect>();

	[CompilerGenerated]
	private bool AECOCOFMLME__BackingField;

	[CompilerGenerated]
	private bool JFOHPFFGCEE__BackingField;

	[CompilerGenerated]
	private uint DIHJIEFPDLD__BackingField;

	[CompilerGenerated]
	private LGNNECOBCMJ PHBAICHEEML__BackingField;

	private readonly Dictionary<Renderer, CGMPBHGGADB> ADFIIDDMOOC = new Dictionary<Renderer, CGMPBHGGADB>();

	private readonly Dictionary<GameObject, Material> DMHAACOKDFA = new Dictionary<GameObject, Material>();

	private JPFGGEFGCEG PJCPKEFNPKK;

	private const float JFINNPLEAAN = 0.0001f;

	private const float LDDAGNCOBAH = 0.09f;

	private const float EKAGPBHFGOG = 5E-05f;

	private const float HPLIELDGNJP = 4f;

	private StickerWall ALJKKFEFCCB;

	private bool FLKMAFDOFKM;

	private readonly List<OCBCMFOBANC> AKGMAKLPCAI = new List<OCBCMFOBANC>();

	private readonly Dictionary<string, (Vector4 bounds, float radius)> FHNALHEMJHI = new Dictionary<string, (Vector4, float)>();

	private uint OPCJILHKPMM;

	private uint PMPBDDFOKEE;

	private GameObject GFCNFNCDDDP;

	private Vector2 IHNMPKBNKHE;

	private bool NJMEJLGECAH;

	private bool PIBLFJMMDCD;

	private Color DOOCKHPJHHK;

	private GameObject MPKFLJMOCNG;

	private Mesh NCIEPHBBINK;

	private Mesh HMJLPNKCGND;

	private Mesh FHCBENPFAKI;

	private readonly Dictionary<JPFGGEFGCEG, (Vector2 position, float rotation, bool mirror, bool placed, bool active)> KIMADDDMHNJ = new Dictionary<JPFGGEFGCEG, (Vector2, float, bool, bool, bool)>();

	private readonly HashSet<JPFGGEFGCEG> GHPFBBIOBKL = new HashSet<JPFGGEFGCEG>();

	public Transform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EIJPCJIILFC__BackingField = value;
		}
	}

	public Vector2 OCIPEFDNGOB
	{
		[CompilerGenerated]
		get
		{
			return HMJKKPIBBJP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HMJKKPIBBJP__BackingField = value;
		}
	}

	public bool LIBPPNCJFJB
	{
		[CompilerGenerated]
		get
		{
			return AECOCOFMLME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AECOCOFMLME__BackingField = value;
		}
	}

	public bool NIHCCDEGHHE => MEEDMDMIPFM != null;

	public bool AFFJPPPMDLD
	{
		[CompilerGenerated]
		get
		{
			return JFOHPFFGCEE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JFOHPFFGCEE__BackingField = value;
		}
	}

	public uint FELJPPCKCLO
	{
		[CompilerGenerated]
		get
		{
			return DIHJIEFPDLD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DIHJIEFPDLD__BackingField = value;
		}
	}

	public uint BKGGEFEJHCM => PMPBDDFOKEE;

	public LGNNECOBCMJ OONOPAJNACL
	{
		[CompilerGenerated]
		get
		{
			return PHBAICHEEML__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PHBAICHEEML__BackingField = value;
		}
	}

	public event Action DMHBIJDDLPH;

	private void NMKMNOJDHIO(bool BMHPGNABHBG)
	{
		AFFJPPPMDLD = true;
		if (!BMHPGNABHBG)
		{
			DLDGJFIJEBG();
		}
		FCNEMOKDLMN = HOFPLFPNJKJ(BFDICLEHPPO: false);
		OHOOKIMPANP(FCNEMOKDLMN);
		NGANOFOECID();
	}

	public bool FKCDOGNOFGB(FreeStickerLayout AFCNNBHAJKO)
	{
		if (!AFFJPPPMDLD || AFCNNBHAJKO == null || AFCNNBHAJKO.version != 1 || AFCNNBHAJKO.furnitureId != ALJKKFEFCCB.FCPGFIFHLFO || AFCNNBHAJKO.size != OCIPEFDNGOB || AFCNNBHAJKO.placements == null || AFCNNBHAJKO.placements.Count > 2048)
		{
			return false;
		}
		int num = 0;
		foreach (FreeStickerPlacement placement in AFCNNBHAJKO.placements)
		{
			if (placement != null && placement.handmadeGuid == 0 && ++num > 512)
			{
				PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.LPIDLEJDGIB);
				return false;
			}
		}
		bool dOPNDNCHIAB = OONOPAJNACL != null && OONOPAJNACL.MDJHNFDFDJD;
		OONOPAJNACL?.OCHEEHEMFOP(DOPNDNCHIAB: false);
		FreeStickerLayout aFCNNBHAJKO = HOFPLFPNJKJ(BFDICLEHPPO: false);
		bool iMBDBDFDNLH = LIBPPNCJFJB;
		try
		{
			EFDKDMJCMGH(AFCNNBHAJKO);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("[FreeSticker] Snapshot rejected: " + ex.Message);
			try
			{
				EFDKDMJCMGH(aFCNNBHAJKO, PMMJJBGHACL: true);
				LIBPPNCJFJB = iMBDBDFDNLH;
			}
			catch (Exception ex2)
			{
				AFFJPPPMDLD = false;
				Debug.LogError("[FreeSticker] Snapshot restoration failed: " + ex2);
			}
			return false;
		}
		finally
		{
			OONOPAJNACL?.OCHEEHEMFOP(dOPNDNCHIAB);
		}
	}

	public void CFOHMHMEFEM()
	{
		NGANOFOECID();
		DMHBIJDDLPH?.Invoke();
	}

	public FreeStickerLayout FMGMCEJGNEJ()
	{
		return HOFPLFPNJKJ(BFDICLEHPPO: true);
	}

	private void DKBOJOPOLGE(GameObject GMMOMGEMNBG, JPFGGEFGCEG OIAPNLFMIFI)
	{
		DMHAACOKDFA.get_Item(GMMOMGEMNBG).renderQueue = OIAPNLFMIFI?.GCBFCGLEPFJ ?? 3000;
		MeshRenderer component = GMMOMGEMNBG.transform.Find("Root/ImgBg").GetComponent<MeshRenderer>();
		component.sortingLayerID = 0;
		component.sortingOrder = 0;
	}

	public bool FFKMPGMGHIB()
	{
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item.CMGJMNLMCPC && !AKDGPIDJFHN(item, item.MDOEPDEILIN.localPosition, item.MDOEPDEILIN.rotation, item.MDOEPDEILIN.mirror))
			{
				return true;
			}
		}
		return false;
	}

	public void HBHNKIMMHJF(uint GMMOMGEMNBG)
	{
		if (GMMOMGEMNBG != PMPBDDFOKEE)
		{
			PMPBDDFOKEE = GMMOMGEMNBG;
			CFOHMHMEFEM();
		}
	}

	private static (Vector2 position, float rotation, bool mirror, bool placed, bool active) FCCPKIJCOKE(JPFGGEFGCEG OIAPNLFMIFI)
	{
		return (position: OIAPNLFMIFI.MDOEPDEILIN.localPosition, rotation: OIAPNLFMIFI.MDOEPDEILIN.rotation, mirror: OIAPNLFMIFI.MDOEPDEILIN.mirror, placed: OIAPNLFMIFI.CMGJMNLMCPC, active: OIAPNLFMIFI.MFAEDABLJDB != null && OIAPNLFMIFI.MFAEDABLJDB.gameObject.activeSelf);
	}

	private void CDNPHHKFEMD()
	{
		foreach (CGMPBHGGADB value in ADFIIDDMOOC.Values)
		{
			value.Dispose();
		}
		ADFIIDDMOOC.Clear();
		if (PJCPKEFNPKK != null && PJCPKEFNPKK.MFAEDABLJDB != null)
		{
			PJCPKEFNPKK.NKHJDBBCCPL = 0f;
			PJCPKEFNPKK.KHHAIAPMDAF();
		}
		PJCPKEFNPKK = null;
	}

	public string BEKADFGFLPC()
	{
		int num = 0;
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item.CMGJMNLMCPC)
			{
				if (item.MDOEPDEILIN.handmadeGuid == 0 && ++num > 512)
				{
					return LCHIIKEKINL.LPIDLEJDGIB;
				}
				FreeStickerPlacement mDOEPDEILIN = item.MDOEPDEILIN;
				if (JENIGPMEODA(item, mDOEPDEILIN.localPosition, mDOEPDEILIN.rotation, mDOEPDEILIN.mirror) != null)
				{
					return LCHIIKEKINL.EJFAEFHELMP;
				}
			}
		}
		return null;
	}

	private static bool KEPDAJMIIND(Transform OIAPNLFMIFI, Dictionary<MeshFilter, Mesh> EOBLGLAOHBA, out Vector4 BLPFCCCIHMH, out float KKLLNAOJDIL)
	{
		KKLLNAOJDIL = 0f;
		List<Vector2> list = new List<Vector2>();
		bool flag = false;
		Vector2 vector = Vector2.zero;
		Vector2 vector2 = Vector2.zero;
		Matrix4x4 matrix4x = Matrix4x4.Scale(OIAPNLFMIFI.localScale) * OIAPNLFMIFI.worldToLocalMatrix;
		Renderer[] componentsInChildren = OIAPNLFMIFI.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!renderer.enabled || !renderer.gameObject.activeInHierarchy)
			{
				continue;
			}
			Mesh value = null;
			SkinnedMeshRenderer skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
			Bounds bounds;
			if (skinnedMeshRenderer != null && skinnedMeshRenderer.sharedMesh != null)
			{
				bounds = skinnedMeshRenderer.localBounds;
			}
			else
			{
				MeshFilter component = renderer.GetComponent<MeshFilter>();
				if (!(renderer is MeshRenderer) || component == null)
				{
					continue;
				}
				value = component.sharedMesh;
				if (value == null && !EOBLGLAOHBA.TryGetValue(component, out value))
				{
					continue;
				}
				bounds = value.bounds;
			}
			Matrix4x4 matrix4x2 = matrix4x * renderer.transform.localToWorldMatrix;
			Vector3[] array = ((value != null && value.isReadable) ? value.vertices : null);
			int num = ((array != null && array.Length != 0) ? array.Length : 8);
			for (int j = 0; j < num; j++)
			{
				Vector3 point = ((array != null && array.Length != 0) ? array[j] : (bounds.center + Vector3.Scale(bounds.extents, new Vector3(((j & 1) != 0) ? 1 : (-1), ((j & 2) != 0) ? 1 : (-1), ((j & 4) != 0) ? 1 : (-1)))));
				Vector2 vector3 = matrix4x2.MultiplyPoint3x4(point);
				if (!HDPDHEEPPCE.KHJMECKLPGG(vector3.x) || !HDPDHEEPPCE.KHJMECKLPGG(vector3.y))
				{
					BLPFCCCIHMH = default;
					return false;
				}
				list.Add(vector3);
				if (!flag)
				{
					vector = (vector2 = vector3);
					flag = true;
				}
				else
				{
					vector = Vector2.Min(vector, vector3);
					vector2 = Vector2.Max(vector2, vector3);
				}
			}
		}
		Vector2 vector4 = (vector + vector2) * 0.5f;
		Vector2 vector5 = (vector2 - vector) * 0.5f;
		foreach (Vector2 item in list)
		{
			KKLLNAOJDIL = Mathf.Max(KKLLNAOJDIL, (item - vector4).magnitude);
		}
		BLPFCCCIHMH = new Vector4(vector4.x, vector4.y, vector5.x, vector5.y);
		if (flag && vector5.x > 0f)
		{
			return vector5.y > 0f;
		}
		return false;
	}

	public static float NAIBJLBFKPI(float DHGMFPJDFNG)
	{
		return (float)(Math.Round(((double)DHGMFPJDFNG % 360.0 + 360.0) % 360.0 / 3.0, MidpointRounding.AwayFromZero) % 120.0 * 3.0);
	}

	private Rect NOKBGPBFBLG(Rect ODKMBEEDKME, float KABDNJFGKME)
	{
		Camera main = Camera.main;
		if (main == null || MEEDMDMIPFM == null)
		{
			return ODKMBEEDKME;
		}
		Vector3 vector = new Vector3(ODKMBEEDKME.center.x, ODKMBEEDKME.center.y, KABDNJFGKME);
		Vector3 vector2 = main.WorldToScreenPoint(MEEDMDMIPFM.TransformPoint(vector));
		if (vector2.z <= 0f)
		{
			return ODKMBEEDKME;
		}
		Vector2 vector3 = main.WorldToScreenPoint(MEEDMDMIPFM.TransformPoint(vector + Vector3.right * 0.001f));
		Vector2 vector4 = main.WorldToScreenPoint(MEEDMDMIPFM.TransformPoint(vector + Vector3.up * 0.001f));
		Vector2 mGKACLJINJA = new Vector2((vector3 - (Vector2)vector2).magnitude / 0.001f, (vector4 - (Vector2)vector2).magnitude / 0.001f);
		return LIEJPMHCEBM(ODKMBEEDKME, mGKACLJINJA);
	}

	private static Rect LIEJPMHCEBM(Rect ODKMBEEDKME, Vector2 MGKACLJINJA)
	{
		if (!HDPDHEEPPCE.KHJMECKLPGG(MGKACLJINJA.x) || !HDPDHEEPPCE.KHJMECKLPGG(MGKACLJINJA.y) || MGKACLJINJA.x <= 0.001f || MGKACLJINJA.y <= 0.001f)
		{
			return ODKMBEEDKME;
		}
		Vector2 vector = new Vector2(4f / MGKACLJINJA.x, 4f / MGKACLJINJA.y);
		return Rect.MinMaxRect(ODKMBEEDKME.xMin - vector.x, ODKMBEEDKME.yMin - vector.y, ODKMBEEDKME.xMax + vector.x, ODKMBEEDKME.yMax + vector.y);
	}

	public bool GLBOFIHACLD(JPFGGEFGCEG OIAPNLFMIFI, Vector2 JKHBNJIDIBE, out Vector2 OPADFCOKLIM)
	{
		HJJDNAJMFMA hJJDNAJMFMA = new HJJDNAJMFMA(this, OIAPNLFMIFI);
		List<Vector2> list = new List<Vector2>();
		HashSet<Vector2> hashSet = new HashSet<Vector2>();
		OCBCMFOBANC oCBCMFOBANC = hJJDNAJMFMA.LJKPONAPCDD(Vector2.zero);
		Vector2 dPMEPAOLEDB = oCBCMFOBANC.DPMEPAOLEDB;
		Vector2 lLNFIDOBHCG = oCBCMFOBANC.LLNFIDOBHCG;
		if (hashSet.Add(JKHBNJIDIBE))
		{
			list.Add(JKHBNJIDIBE);
		}
		Vector2 item = dPMEPAOLEDB - lLNFIDOBHCG;
		if (hashSet.Add(item))
		{
			list.Add(item);
		}
		foreach (OCBCMFOBANC item3 in hJJDNAJMFMA.BHELNKPCMGF)
		{
			Rect rect = item3.KLHFEKGGHDN;
			Vector2 item2 = new Vector2(rect.xMax + dPMEPAOLEDB.x, rect.center.y) - lLNFIDOBHCG;
			if (hashSet.Add(item2))
			{
				list.Add(item2);
			}
			item2 = new Vector2(rect.xMin - dPMEPAOLEDB.x, rect.center.y) - lLNFIDOBHCG;
			if (hashSet.Add(item2))
			{
				list.Add(item2);
			}
			item2 = new Vector2(rect.center.x, rect.yMax + dPMEPAOLEDB.y) - lLNFIDOBHCG;
			if (hashSet.Add(item2))
			{
				list.Add(item2);
			}
			item2 = new Vector2(rect.center.x, rect.yMin - dPMEPAOLEDB.y) - lLNFIDOBHCG;
			if (hashSet.Add(item2))
			{
				list.Add(item2);
			}
		}
		foreach (Vector2 item4 in list)
		{
			if (HDPDHEEPPCE.DHDKHEFJBMC(item4, hJJDNAJMFMA.KHDOHAOPMGH, out OPADFCOKLIM))
			{
				return true;
			}
		}
		foreach (Vector2 item5 in list)
		{
			OCBCMFOBANC oCBCMFOBANC2 = hJJDNAJMFMA.LJKPONAPCDD(item5);
			float fFJNBOFAEKN = Mathf.Max(0f, snapThreshold);
			if (HDPDHEEPPCE.DHDKHEFJBMC(HDPDHEEPPCE.BCBJBHOCOKG(item5, oCBCMFOBANC2, OCIPEFDNGOB, hJJDNAJMFMA.BKJFPMGIEFJ(oCBCMFOBANC2, fFJNBOFAEKN), fFJNBOFAEKN, hJJDNAJMFMA.JHLGMLFOHDM, Bans), hJJDNAJMFMA.KHDOHAOPMGH, out OPADFCOKLIM))
			{
				return true;
			}
		}
		OPADFCOKLIM = JKHBNJIDIBE;
		return false;
	}

	private string JENIGPMEODA(JPFGGEFGCEG OIAPNLFMIFI, Vector2 OPADFCOKLIM, float DHGMFPJDFNG, bool ONNHDJNINMJ, HJJDNAJMFMA AJBCCPILJJM = null)
	{
		IHLIMPKMAMA iHLIMPKMAMA = OIAPNLFMIFI.MFAEDABLJDB.IKFKMEDHPLI;
		if (OIAPNLFMIFI.MDOEPDEILIN.handmadeGuid == 0 && OIAPNLFMIFI.MDOEPDEILIN.configId > 32767)
		{
			return "Ordinary configId exceeds the 15-bit protocol range.";
		}
		if (!iHLIMPKMAMA.JDEPGPMNDLF.Contains(FELJPPCKCLO))
		{
			return "Item is not allowed on this wall.";
		}
		if ((OIAPNLFMIFI.HFMEINEPBBE == COAFAECBGHI.Aabb && Mathf.Abs(Mathf.DeltaAngle(DHGMFPJDFNG, Mathf.Round(DHGMFPJDFNG / 90f) * 90f)) > 0.001f) || (iHLIMPKMAMA.CGCDEOAOIAO && Mathf.Abs(Mathf.DeltaAngle(DHGMFPJDFNG, 0f)) > 0.001f) || ((iHLIMPKMAMA.ONNHDJNINMJ || iHLIMPKMAMA.GBPGEPLGCIK) & ONNHDJNINMJ))
		{
			return "Rotation or mirror violates the item configuration.";
		}
		if (!KOJMCGCKGAJ(OPADFCOKLIM, DHGMFPJDFNG, ONNHDJNINMJ, out var CGEDGHJHMLP, out var JOEDLJNLCOB))
		{
			return "Position or angle is outside the protocol range.";
		}
		OCBCMFOBANC oCBCMFOBANC = AJBCCPILJJM?.LJKPONAPCDD(OPADFCOKLIM) ?? OIAPNLFMIFI.LJKPONAPCDD(OPADFCOKLIM, DHGMFPJDFNG, ONNHDJNINMJ);
		OCBCMFOBANC oCBCMFOBANC2 = AJBCCPILJJM?.ADIOIBENKHD(CGEDGHJHMLP) ?? OIAPNLFMIFI.LJKPONAPCDD(CGEDGHJHMLP, JOEDLJNLCOB, ONNHDJNINMJ);
		if (!HDPDHEEPPCE.BPBGGLJHHIO(oCBCMFOBANC, OCIPEFDNGOB, Bans))
		{
			return "Placement is outside the editable area or inside a banned area.";
		}
		if (!HDPDHEEPPCE.BPBGGLJHHIO(oCBCMFOBANC2, OCIPEFDNGOB, Bans))
		{
			return "Quantized placement is outside the editable area or inside a banned area.";
		}
		if (AJBCCPILJJM != null)
		{
			if (!AJBCCPILJJM.BGDNCMOGHOA(oCBCMFOBANC, oCBCMFOBANC2))
			{
				return null;
			}
			return "Placements overlap.";
		}
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item != OIAPNLFMIFI && (item.CMGJMNLMCPC || (!(item.MFAEDABLJDB == null) && item.MFAEDABLJDB.gameObject.activeSelf)))
			{
				if (HDPDHEEPPCE.IGGEBPGCEDO(oCBCMFOBANC, item.OIIJCLGOLKF))
				{
					return "Placements overlap.";
				}
				if (KOJMCGCKGAJ(item.MDOEPDEILIN.localPosition, item.MDOEPDEILIN.rotation, item.MDOEPDEILIN.mirror, out var CGEDGHJHMLP2, out var JOEDLJNLCOB2) && HDPDHEEPPCE.IGGEBPGCEDO(oCBCMFOBANC2, item.LJKPONAPCDD(CGEDGHJHMLP2, JOEDLJNLCOB2, item.MDOEPDEILIN.mirror)))
				{
					return "Quantized placements overlap.";
				}
			}
		}
		return null;
	}

	private static (uint config, uint guid, Vector2 position, float angle, bool mirror) OPIKEHLJPDM(FreeStickerPlacement FGBBNAOCOJJ)
	{
		KOJMCGCKGAJ(FGBBNAOCOJJ.localPosition, FGBBNAOCOJJ.rotation, FGBBNAOCOJJ.mirror, out var CGEDGHJHMLP, out var JOEDLJNLCOB);
		return (config: FGBBNAOCOJJ.configId, guid: FGBBNAOCOJJ.handmadeGuid, position: CGEDGHJHMLP, angle: JOEDLJNLCOB, mirror: FGBBNAOCOJJ.mirror);
	}

	public void OCIELCIDCJJ(JPFGGEFGCEG OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && OIAPNLFMIFI.CMGJMNLMCPC)
		{
			OIAPNLFMIFI.MDOEPDEILIN.mirror = !OIAPNLFMIFI.MDOEPDEILIN.mirror;
			OIAPNLFMIFI.KHHAIAPMDAF();
			CFOHMHMEFEM();
		}
	}

	public bool BGDNCMOGHOA(JPFGGEFGCEG OIAPNLFMIFI)
	{
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item != OIAPNLFMIFI && (item.CMGJMNLMCPC || (item.MFAEDABLJDB != null && item.MFAEDABLJDB.gameObject.activeSelf)) && HDPDHEEPPCE.IGGEBPGCEDO(OIAPNLFMIFI.OIIJCLGOLKF, item.OIIJCLGOLKF))
			{
				return true;
			}
		}
		return false;
	}

	public bool DPKIFEBIKEK(StickerWall LGELKGHDMLN, BEJOBBHMBNI OHOBGIGFMNL, IList<Vector4> GEJGDFKNKJM)
	{
		if (NIHCCDEGHHE || !LGELKGHDMLN.CPIMAJLHEIL)
		{
			return false;
		}
		ALJKKFEFCCB = LGELKGHDMLN;
		FELJPPCKCLO = OHOBGIGFMNL.HIJHNIKPIGO;
		DOOCKHPJHHK = Color.clear;
		RepeatedField<uint> repeatedField = OHOBGIGFMNL.COEOLHAMEBA;
		if (repeatedField.Count == 4)
		{
			DOOCKHPJHHK = new Color((float)repeatedField[0] / 255f, (float)repeatedField[1] / 255f, (float)repeatedField[2] / 255f, (float)repeatedField[3] / 255f);
		}
		else
		{
			Debug.LogWarning("[FreeSticker] Expected four frame_color RGBA values, wallId=" + FELJPPCKCLO);
		}
		OCIPEFDNGOB = LGELKGHDMLN.CFDNPCDMCCJ;
		if (OCIPEFDNGOB.x <= 0f || OCIPEFDNGOB.y <= 0f)
		{
			return false;
		}
		OPCJILHKPMM = Singleton<EFGLCGLPMEC>.Instance.DKPJKOJKKOA(LGELKGHDMLN.FCPGFIFHLFO);
		PMPBDDFOKEE = OPCJILHKPMM;
		MEEDMDMIPFM = new GameObject("FreeStickerRoot").transform;
		MEEDMDMIPFM.SetParent(LGELKGHDMLN.transform.parent, worldPositionStays: false);
		MEEDMDMIPFM.localRotation = LGELKGHDMLN.transform.localRotation;
		MEEDMDMIPFM.localScale = LGELKGHDMLN.transform.localScale;
		MEEDMDMIPFM.position = LGELKGHDMLN.transform.TransformPoint(new Vector3((0f - OCIPEFDNGOB.x) * 0.5f, (0f - OCIPEFDNGOB.y) * 0.5f, 0.11f));
		Bans.Clear();
		foreach (Vector4 item in GEJGDFKNKJM)
		{
			Bans.Add(HDPDHEEPPCE.JLKPCEEJOCA(item, OCIPEFDNGOB, LGELKGHDMLN.MHPACOAEGAP, LGELKGHDMLN.BDLCFMBLHMN));
		}
		FLKMAFDOFKM = LGELKGHDMLN.gameObject.activeSelf;
		LGELKGHDMLN.gameObject.SetActive(value: false);
		try
		{
			bool flag = Singleton<EFGLCGLPMEC>.Instance.KAGBODCPFGB(FELJPPCKCLO, out var DMLAAAJAFLL);
			if (flag)
			{
				OPCJILHKPMM = (PMPBDDFOKEE = DMLAAAJAFLL.LDMADIIBOKI);
				foreach (FreeStickerPlacement placement in Singleton<EFGLCGLPMEC>.Instance.NHMNLHNGJLE(LGELKGHDMLN.FCPGFIFHLFO, OCIPEFDNGOB, DMLAAAJAFLL).placements)
				{
					JPFGGEFGCEG jPFGGEFGCEG = CPHAJOBJLKL(LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(placement.configId), placement.handmadeGuid) ?? throw new InvalidOperationException("Missing saved sticker geometry.");
					jPFGGEFGCEG.MDOEPDEILIN = placement;
					jPFGGEFGCEG.CMGJMNLMCPC = true;
					jPFGGEFGCEG.KHHAIAPMDAF();
				}
			}
			else
			{
				foreach (StickerClickDragItem item2 in LGELKGHDMLN.MLBLHNDKPJD())
				{
					JPFGGEFGCEG jPFGGEFGCEG2 = CPHAJOBJLKL(item2.IKFKMEDHPLI, item2.OKLIOBFOMNI ? item2.FHIOIPCEOKC : 0u);
					if (jPFGGEFGCEG2 == null)
					{
						throw new InvalidOperationException("Missing sticker geometry.");
					}
					jPFGGEFGCEG2.MDOEPDEILIN.localPosition = MEEDMDMIPFM.InverseTransformPoint(item2.transform.position);
					jPFGGEFGCEG2.MDOEPDEILIN.rotation = item2.transform.localEulerAngles.z;
					Vector3 localScale = item2.transform.localScale;
					jPFGGEFGCEG2.MDOEPDEILIN.mirror = localScale.x * localScale.y < 0f;
					if (localScale.y < 0f)
					{
						jPFGGEFGCEG2.MDOEPDEILIN.rotation = Mathf.Repeat(jPFGGEFGCEG2.MDOEPDEILIN.rotation + 180f, 360f);
					}
					if (jPFGGEFGCEG2.HFMEINEPBBE == COAFAECBGHI.Aabb)
					{
						jPFGGEFGCEG2.MDOEPDEILIN.rotation = Mathf.Round(jPFGGEFGCEG2.MDOEPDEILIN.rotation / 90f) * 90f;
					}
					jPFGGEFGCEG2.CMGJMNLMCPC = true;
					jPFGGEFGCEG2.KHHAIAPMDAF();
				}
			}
			NMKMNOJDHIO(flag);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("[FreeSticker] Failed to initialize wall: " + ex);
			CIHOBLAFLGL();
			return false;
		}
	}

	private void NEJOLJPDODD(JPFGGEFGCEG OIAPNLFMIFI)
	{
		if (!OIAPNLFMIFI.CMGJMNLMCPC)
		{
			if (CKGOHEAIACG.FFFFOCIJAFN(OIAPNLFMIFI.MFAEDABLJDB.IKFKMEDHPLI.PAPJDGEPNMB))
			{
				Singleton<EFGLCGLPMEC>.Instance.JOIJPDBHEMC(OIAPNLFMIFI.MDOEPDEILIN.configId, OIAPNLFMIFI.MDOEPDEILIN.handmadeGuid);
			}
			OIAPNLFMIFI.CMGJMNLMCPC = true;
		}
		OIAPNLFMIFI.KHHAIAPMDAF();
		CFOHMHMEFEM();
	}

	public bool ABHFBNLBLKE()
	{
		if (!AFFJPPPMDLD || FCNEMOKDLMN == null)
		{
			return false;
		}
		bool dOPNDNCHIAB = OONOPAJNACL != null && OONOPAJNACL.MDJHNFDFDJD;
		OONOPAJNACL?.OCHEEHEMFOP(DOPNDNCHIAB: false);
		FreeStickerLayout aFCNNBHAJKO = HOFPLFPNJKJ(BFDICLEHPPO: false);
		bool iMBDBDFDNLH = LIBPPNCJFJB;
		try
		{
			EFDKDMJCMGH(FCNEMOKDLMN, PMMJJBGHACL: true);
			LIBPPNCJFJB = false;
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("[FreeSticker] Initial layout restoration failed: " + ex);
			try
			{
				EFDKDMJCMGH(aFCNNBHAJKO, PMMJJBGHACL: true);
				LIBPPNCJFJB = iMBDBDFDNLH;
			}
			catch (Exception ex2)
			{
				AFFJPPPMDLD = false;
				Debug.LogError("[FreeSticker] Draft restoration failed: " + ex2);
			}
			return false;
		}
		finally
		{
			OONOPAJNACL?.OCHEEHEMFOP(dOPNDNCHIAB);
		}
	}

	public EFGLCGLPMEC.FFHPMIIIBDM COGOLDOCAIF()
	{
		string text = BEKADFGFLPC();
		if (text != null)
		{
			throw new InvalidOperationException(text);
		}
		EFGLCGLPMEC.FFHPMIIIBDM result = EFGLCGLPMEC.DPFHBFGOACK(FMGMCEJGNEJ());
		List<OCBCMFOBANC> list = new List<OCBCMFOBANC>();
		foreach (JPFGGEFGCEG item in Items)
		{
			if (!item.CMGJMNLMCPC)
			{
				continue;
			}
			EFGLCGLPMEC.GCJGGINLNCM(EFGLCGLPMEC.AEJABBCCKBD(item.MDOEPDEILIN.localPosition.x, item.MDOEPDEILIN.localPosition.y, item.MDOEPDEILIN.mirror, item.MDOEPDEILIN.rotation), out var MDLJCPCEJCM, out var JNMGEKPDOCF, out var ONNHDJNINMJ, out var LLKOLAIIBDB);
			OCBCMFOBANC oCBCMFOBANC = item.LJKPONAPCDD(new Vector2(MDLJCPCEJCM, JNMGEKPDOCF), LLKOLAIIBDB, ONNHDJNINMJ);
			if (!HDPDHEEPPCE.BPBGGLJHHIO(oCBCMFOBANC, OCIPEFDNGOB, Bans))
			{
				throw new InvalidOperationException("Quantized placement outside wall.");
			}
			foreach (OCBCMFOBANC item2 in list)
			{
				if (HDPDHEEPPCE.IGGEBPGCEDO(oCBCMFOBANC, item2))
				{
					throw new InvalidOperationException("Quantized placements overlap.");
				}
			}
			list.Add(oCBCMFOBANC);
		}
		return result;
	}

	private static bool KFFEPPPAAJM(Transform OIAPNLFMIFI, Dictionary<MeshFilter, Mesh> EOBLGLAOHBA, List<UnityEngine.Object> JPDBIPELKJK)
	{
		LODForScene[] componentsInChildren = OIAPNLFMIFI.GetComponentsInChildren<LODForScene>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			List<LODForScene.SceneLODStruct> pcSceneLODs = componentsInChildren[i].pcSceneLODs;
			if (pcSceneLODs == null)
			{
				continue;
			}
			foreach (LODForScene.SceneLODStruct item in pcSceneLODs)
			{
				MeshFilter meshFilters = item.meshFilters;
				if (meshFilters == null || meshFilters.sharedMesh != null || EOBLGLAOHBA.ContainsKey(meshFilters))
				{
					continue;
				}
				MeshRenderer component = meshFilters.GetComponent<MeshRenderer>();
				if (component == null || !component.enabled || !component.gameObject.activeInHierarchy)
				{
					continue;
				}
				Mesh mesh = null;
				if (!string.IsNullOrEmpty(item.lodMeshPaths))
				{
					if (item.meshTypes == LODForScene.HGDCJICIAPJ.Mesh)
					{
						mesh = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Mesh>(item.lodMeshPaths);
						if (mesh != null)
						{
							JPDBIPELKJK.Add(mesh);
						}
					}
					else
					{
						GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(item.lodMeshPaths);
						if (gameObject != null)
						{
							JPDBIPELKJK.Add(gameObject);
							MeshFilter[] componentsInChildren2 = gameObject.GetComponentsInChildren<MeshFilter>(includeInactive: true);
							foreach (MeshFilter meshFilter in componentsInChildren2)
							{
								if (!(meshFilter.sharedMesh == null) && !(meshFilter.sharedMesh.name != item.lodMeshName))
								{
									mesh = meshFilter.sharedMesh;
									break;
								}
							}
						}
					}
				}
				if (mesh == null)
				{
					Debug.LogError("[FreeSticker] Missing LOD measurement mesh: " + item.lodMeshPaths + ":" + item.lodMeshName);
					return false;
				}
				EOBLGLAOHBA.Add(meshFilters, mesh);
			}
		}
		return true;
	}

	private static void KEECMICBDKI(List<JPFGGEFGCEG> FJCKKPPFOEF, JPFGGEFGCEG AEGBDPPNNHC, Dictionary<Renderer, CGMPBHGGADB> NDKKNCMCIGD)
	{
		KNIJFPNMBPB CS_0024_003C_003E8__locals6 = new KNIJFPNMBPB();
		CS_0024_003C_003E8__locals6.selected = AEGBDPPNNHC;
		Camera main = Camera.main;
		List<(JPFGGEFGCEG, int, int, int, float, int)> list = new List<(JPFGGEFGCEG, int, int, int, float, int)>();
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			JPFGGEFGCEG jPFGGEFGCEG = FJCKKPPFOEF.get_Item(i);
			int num = int.MinValue;
			int num2 = int.MinValue;
			int num3 = 0;
			Vector3 vector = jPFGGEFGCEG.MFAEDABLJDB.transform.position;
			Renderer[] array = jPFGGEFGCEG.KOGDDPLFAPL;
			foreach (Renderer renderer in array)
			{
				if (!(renderer == null) && renderer.enabled && renderer.gameObject.activeInHierarchy)
				{
					num = Mathf.Max(num, SortingLayer.GetLayerValueFromID(renderer.sortingLayerID));
					num2 = Mathf.Max(num2, renderer.sortingOrder);
					num3 = Mathf.Max(num3, DHLCBBNKEIC(renderer));
					vector = renderer.bounds.center;
				}
			}
			float item;
			if (main == null)
			{
				item = 0f;
			}
			else
			{
				item = (main.orthographic ? Vector3.Dot(vector - main.transform.position, main.transform.forward) : (vector - main.transform.position).sqrMagnitude);
			}
			list.Add((jPFGGEFGCEG, num, num2, num3, item, i));
		}
		list.Sort(((JPFGGEFGCEG item, int layer, int sorting, int queue, float distance, int index) a, (JPFGGEFGCEG item, int layer, int sorting, int queue, float distance, int index) b) =>
		{
			if (a.item == CS_0024_003C_003E8__locals6.selected)
			{
				if (b.item != CS_0024_003C_003E8__locals6.selected)
				{
					return 1;
				}
				return 0;
			}
			if (b.item == CS_0024_003C_003E8__locals6.selected)
			{
				return -1;
			}
			int num5 = a.layer.CompareTo(b.layer);
			if (num5 == 0)
			{
				num5 = a.sorting.CompareTo(b.sorting);
			}
			if (num5 == 0)
			{
				num5 = a.queue.CompareTo(b.queue);
			}
			if (num5 == 0)
			{
				num5 = b.distance.CompareTo(a.distance);
			}
			return (num5 != 0) ? num5 : a.index.CompareTo(b.index);
		});
		int hKAOAFCKCIP = 3000;
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			JPFGGEFGCEG item2 = list.get_Item(num4).Item1;
			if (item2 == CS_0024_003C_003E8__locals6.selected)
			{
				item2.GCBFCGLEPFJ = hKAOAFCKCIP++;
			}
			hKAOAFCKCIP = JHAGFILHMOJ(item2, hKAOAFCKCIP, NDKKNCMCIGD);
			if (item2 != CS_0024_003C_003E8__locals6.selected)
			{
				item2.GCBFCGLEPFJ = hKAOAFCKCIP++;
			}
		}
	}

	private void OHOOKIMPANP(FreeStickerLayout AFCNNBHAJKO)
	{
		GFEHOPGBBAG = ((AFCNNBHAJKO.backgroundId == 0) ? 1u : AFCNNBHAJKO.backgroundId);
		MLBAGAEBEBA.Clear();
		foreach (FreeStickerPlacement placement in AFCNNBHAJKO.placements)
		{
			(uint, uint, Vector2, float, bool) key = OPIKEHLJPDM(placement);
			MLBAGAEBEBA.TryGetValue(key, out var value);
			MLBAGAEBEBA.set_Item(key, value + 1);
		}
	}

	private static int DHLCBBNKEIC(Renderer PIKMELFJMGI)
	{
		int num = 0;
		Material[] sharedMaterials = PIKMELFJMGI.sharedMaterials;
		foreach (Material material in sharedMaterials)
		{
			if (material != null)
			{
				num = Mathf.Max(num, material.renderQueue);
			}
		}
		SkeletonRenderer component = PIKMELFJMGI.GetComponent<SkeletonRenderer>();
		if (num == 0 && component != null && component.skeletonDataAsset != null)
		{
			AtlasAssetBase[] atlasAssets = component.skeletonDataAsset.atlasAssets;
			foreach (AtlasAssetBase atlasAssetBase in atlasAssets)
			{
				if (atlasAssetBase != null && atlasAssetBase.PrimaryMaterial != null)
				{
					num = Mathf.Max(num, atlasAssetBase.PrimaryMaterial.renderQueue);
				}
			}
		}
		return num;
	}

	public void BLOIFAAMCEG(bool KGLHBNLBMMA, JPFGGEFGCEG AEGBDPPNNHC)
	{
		float num = ((MEEDMDMIPFM != null) ? DHBBHDFGAON() : (-1f));
		if (KGLHBNLBMMA && ADFIIDDMOOC.Count == 0)
		{
			KOINHLDHAEH(AEGBDPPNNHC);
		}
		if (KGLHBNLBMMA)
		{
			NIKLLIGAHJH();
		}
		foreach (JPFGGEFGCEG item in Items)
		{
			bool flag = KGLHBNLBMMA && item != AEGBDPPNNHC && item.CMGJMNLMCPC && GHPFBBIOBKL.Contains(item);
			if (flag && item.JJIPNCPLCCK == null && !NJMEJLGECAH)
			{
				item.JJIPNCPLCCK = GKOKICMPMCB("FreeStickerConflictBackground");
			}
			GameObject jJIPNCPLCCK = item.JJIPNCPLCCK;
			if (jJIPNCPLCCK == null)
			{
				continue;
			}
			bool activeSelf = jJIPNCPLCCK.activeSelf;
			jJIPNCPLCCK.SetActive(flag);
			if (flag)
			{
				if (!activeSelf)
				{
					BILOHIIDDFO(jJIPNCPLCCK, LOILLEENKPO: false);
				}
				CECLIIFEOHK(jJIPNCPLCCK, item.OIIJCLGOLKF, item.NKHJDBBCCPL + num * 5E-05f);
				DKBOJOPOLGE(jJIPNCPLCCK, item);
			}
		}
		if (!KGLHBNLBMMA)
		{
			CDNPHHKFEMD();
		}
	}

	public static bool KEPDAJMIIND(Transform OIAPNLFMIFI, out Vector4 BLPFCCCIHMH, out float KKLLNAOJDIL)
	{
		BLPFCCCIHMH = default;
		KKLLNAOJDIL = 0f;
		Dictionary<MeshFilter, Mesh> eOBLGLAOHBA = new Dictionary<MeshFilter, Mesh>();
		List<UnityEngine.Object> list = new List<UnityEngine.Object>();
		try
		{
			if (!KFFEPPPAAJM(OIAPNLFMIFI, eOBLGLAOHBA, list))
			{
				return false;
			}
			return KEPDAJMIIND(OIAPNLFMIFI, eOBLGLAOHBA, out BLPFCCCIHMH, out KKLLNAOJDIL);
		}
		finally
		{
			foreach (UnityEngine.Object item in list)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item);
			}
		}
	}

	public void KMMLLIOPPNN(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA && MEEDMDMIPFM != null && MPKFLJMOCNG == null)
		{
			MPKFLJMOCNG = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/Handmade/HandmadeBoxItem.prefab");
			if (MPKFLJMOCNG == null)
			{
				throw new InvalidOperationException("Missing editable area background prefab.");
			}
			MPKFLJMOCNG.name = "FreeStickerEditableArea";
			MPKFLJMOCNG.transform.SetParent(MEEDMDMIPFM, worldPositionStays: false);
			MPKFLJMOCNG.transform.localPosition = new Vector3(0f, 0f, -0.01f);
			Animator componentInChildren = MPKFLJMOCNG.GetComponentInChildren<Animator>();
			componentInChildren.keepAnimatorControllerStateOnDisable = true;
			componentInChildren.enabled = false;
			MeshFilter component = MPKFLJMOCNG.transform.Find("Root/ImgBg").GetComponent<MeshFilter>();
			component.transform.parent.localScale = Vector3.one;
			List<Vector3> list = new List<Vector3>();
			List<int> list2 = new List<int>();
			List<Vector2> list3 = new List<Vector2>();
			HDPDHEEPPCE.OIHMLHMFFDN(OCIPEFDNGOB, Bans, list, list2, list3, Mathf.Max(0.001f, editableOutlineWidth), Mathf.Max(0f, editableCornerRadius));
			if (component.sharedMesh.normals.Length != 0 && component.sharedMesh.normals[0].z > 0f)
			{
				for (int i = 0; i < list2.Count; i += 3)
				{
					int value = list2.get_Item(i + 1);
					list2.set_Item(i + 1, list2.get_Item(i + 2));
					list2.set_Item(i + 2, value);
				}
			}
			NCIEPHBBINK = new Mesh
			{
				name = "FreeStickerEditableArea"
			};
			NCIEPHBBINK.SetVertices(list);
			NCIEPHBBINK.SetTriangles(list2, 0);
			NCIEPHBBINK.SetUVs(0, list3);
			NCIEPHBBINK.RecalculateNormals();
			NCIEPHBBINK.RecalculateBounds();
			component.sharedMesh = NCIEPHBBINK;
		}
		if (MPKFLJMOCNG == null)
		{
			return;
		}
		MPKFLJMOCNG.SetActive(KGLHBNLBMMA);
		if (!KGLHBNLBMMA)
		{
			return;
		}
		Transform transform = MPKFLJMOCNG.transform.Find("Root/ImgBg");
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetColor("_Color", DOOCKHPJHHK);
		materialPropertyBlock.SetFloat("_MainTexBrightness", 1f);
		materialPropertyBlock.SetTexture("_MainTex", Texture2D.whiteTexture);
		MeshRenderer[] componentsInChildren = MPKFLJMOCNG.GetComponentsInChildren<MeshRenderer>();
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			meshRenderer.enabled = meshRenderer.gameObject == transform.gameObject;
			if (meshRenderer.enabled)
			{
				meshRenderer.SetPropertyBlock(materialPropertyBlock);
			}
		}
	}

	public void CIHOBLAFLGL()
	{
		FCNEMOKDLMN = null;
		MLBAGAEBEBA.Clear();
		DMLEPNJOPBA.Clear();
		LIBPPNCJFJB = false;
		OONOPAJNACL?.Dispose();
		OONOPAJNACL = null;
		CDNPHHKFEMD();
		if (GFCNFNCDDDP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GFCNFNCDDDP);
		}
		GFCNFNCDDDP = null;
		NJMEJLGECAH = false;
		if (MPKFLJMOCNG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MPKFLJMOCNG);
		}
		MPKFLJMOCNG = null;
		if (NCIEPHBBINK != null)
		{
			UnityEngine.Object.Destroy(NCIEPHBBINK);
		}
		NCIEPHBBINK = null;
		if (FHCBENPFAKI != null)
		{
			UnityEngine.Object.Destroy(FHCBENPFAKI);
		}
		FHCBENPFAKI = null;
		HMJLPNKCGND = null;
		foreach (Material value in DMHAACOKDFA.Values)
		{
			UnityEngine.Object.Destroy(value);
		}
		DMHAACOKDFA.Clear();
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item.JJIPNCPLCCK != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.JJIPNCPLCCK);
			}
			item.MFAEDABLJDB.OJGBGBJAKBO -= DLIBNOCIBNJ;
			EJLDJNIEGDA(item.MFAEDABLJDB);
		}
		Items.Clear();
		KIMADDDMHNJ.Clear();
		GHPFBBIOBKL.Clear();
		FHNALHEMJHI.Clear();
		Bans.Clear();
		if (MEEDMDMIPFM != null)
		{
			UnityEngine.Object.Destroy(MEEDMDMIPFM.gameObject);
		}
		MEEDMDMIPFM = null;
		AFFJPPPMDLD = false;
		if (ALJKKFEFCCB != null)
		{
			ALJKKFEFCCB.gameObject.SetActive(FLKMAFDOFKM);
			ALJKKFEFCCB.AEPHKJEPMDL(Singleton<EFGLCGLPMEC>.Instance.DKPJKOJKKOA(ALJKKFEFCCB.FCPGFIFHLFO));
		}
		Singleton<EFGLCGLPMEC>.Instance.PBGKNEIEPPO();
		DMHBIJDDLPH = null;
	}

	public bool COAJIAIFHLN(JPFGGEFGCEG OIAPNLFMIFI, bool HGHPPBCFBID = false)
	{
		if (!HDPDHEEPPCE.KHJMECKLPGG(OIAPNLFMIFI.MDOEPDEILIN.rotation) || !HDPDHEEPPCE.BPBGGLJHHIO(OIAPNLFMIFI.OIIJCLGOLKF, OCIPEFDNGOB, Bans) || (!HGHPPBCFBID && BGDNCMOGHOA(OIAPNLFMIFI)))
		{
			return false;
		}
		if (HMCCOLLKFKE(OIAPNLFMIFI, OIAPNLFMIFI.MDOEPDEILIN.localPosition, out var CGEDGHJHMLP))
		{
			OIAPNLFMIFI.MDOEPDEILIN.localPosition = CGEDGHJHMLP;
		}
		else if (!HGHPPBCFBID)
		{
			return false;
		}
		OIAPNLFMIFI.MDOEPDEILIN.rotation = NAIBJLBFKPI(OIAPNLFMIFI.MDOEPDEILIN.rotation);
		NEJOLJPDODD(OIAPNLFMIFI);
		return true;
	}

	public void NIJCKENBIHJ()
	{
		for (int num = Items.Count - 1; num >= 0; num--)
		{
			BPHECINOEEH(Items.get_Item(num));
		}
	}

	private void DLIBNOCIBNJ(StickerClickDragItem MPAEEPBKAFK)
	{
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item.MFAEDABLJDB != MPAEEPBKAFK)
			{
				continue;
			}
			item.HFHGKAPFEOA();
			if (ADFIIDDMOOC.Count != 0)
			{
				JPFGGEFGCEG pJCPKEFNPKK = PJCPKEFNPKK;
				CDNPHHKFEMD();
				if (pJCPKEFNPKK != null)
				{
					COFPBKOCJDD(pJCPKEFNPKK);
				}
				else
				{
					KOINHLDHAEH(null);
				}
			}
			break;
		}
	}

	private void NGANOFOECID()
	{
		DMLEPNJOPBA.Clear();
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item.CMGJMNLMCPC)
			{
				(uint, uint, Vector2, float, bool) key = OPIKEHLJPDM(item.MDOEPDEILIN);
				DMLEPNJOPBA.TryGetValue(key, out var value);
				DMLEPNJOPBA.set_Item(key, value + 1);
			}
		}
		LIBPPNCJFJB = ((PMPBDDFOKEE == 0) ? 1 : PMPBDDFOKEE) != GFEHOPGBBAG || DMLEPNJOPBA.Count != MLBAGAEBEBA.Count;
		if (LIBPPNCJFJB)
		{
			return;
		}
		foreach (KeyValuePair<(uint, uint, Vector2, float, bool), int> item2 in DMLEPNJOPBA)
		{
			if (!MLBAGAEBEBA.TryGetValue(item2.Key, out var value2) || value2 != item2.Value)
			{
				LIBPPNCJFJB = true;
				break;
			}
		}
	}

	public bool PLHLIENIHOI()
	{
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item.CMGJMNLMCPC && BGDNCMOGHOA(item))
			{
				return true;
			}
		}
		return false;
	}

	private static void BILOHIIDDFO(GameObject GMMOMGEMNBG, bool LOILLEENKPO)
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetTexture("_MainTex", Texture2D.whiteTexture);
		materialPropertyBlock.SetFloat("_MainTexBrightness", 1f);
		materialPropertyBlock.SetColor("_Color", LOILLEENKPO ? new Color(0.2f, 0.85f, 0.35f, 0.2f) : new Color(0.9f, 0.2f, 0.2f, 0.4f));
		GMMOMGEMNBG.transform.Find("Root/ImgBg").GetComponent<MeshRenderer>().SetPropertyBlock(materialPropertyBlock);
	}

	public bool MGNHEFDOHCB(IHLIMPKMAMA DMLAAAJAFLL, uint FODFCDFMHCG)
	{
		if (FODFCDFMHCG == 0 && !ACLGIJCHDAB())
		{
			return false;
		}
		if (!Singleton<EFGLCGLPMEC>.Instance.FKOBAHKLGFP)
		{
			return false;
		}
		if (!DMLAAAJAFLL.JDEPGPMNDLF.Contains(FELJPPCKCLO))
		{
			return false;
		}
		if (FODFCDFMHCG != 0)
		{
			NIEGLFOPNPO nIEGLFOPNPO = Singleton<EFGLCGLPMEC>.Instance.ECNAEJFBLOH(FODFCDFMHCG);
			if (!DMLAAAJAFLL.GBPGEPLGCIK || nIEGLFOPNPO == null || nIEGLFOPNPO.GCOIMLPPGIH != DMLAAAJAFLL.HGPIFEECAEE)
			{
				return false;
			}
			foreach (JPFGGEFGCEG item in Items)
			{
				if (item.MDOEPDEILIN.handmadeGuid == FODFCDFMHCG)
				{
					return false;
				}
			}
			return Singleton<EFGLCGLPMEC>.Instance.HGFNDKCDHOL(DMLAAAJAFLL.HGPIFEECAEE, FODFCDFMHCG) < 1;
		}
		if (DMLAAAJAFLL.GBPGEPLGCIK)
		{
			return false;
		}
		if (DMLAAAJAFLL.PAPJDGEPNMB == 1)
		{
			return CKGOHEAIACG.GJLCODJPKPJ(DMLAAAJAFLL.PAPJDGEPNMB, DMLAAAJAFLL.IGODHGLMPKI);
		}
		uint iHCHOJFOAAJ = ((DMLAAAJAFLL.PAPJDGEPNMB == 3) ? DMLAAAJAFLL.CICBJAGANKJ : DMLAAAJAFLL.IGODHGLMPKI);
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) > Singleton<EFGLCGLPMEC>.Instance.HGFNDKCDHOL(DMLAAAJAFLL.HGPIFEECAEE);
	}

	private float DHBBHDFGAON()
	{
		Camera main = Camera.main;
		return (main != null && MEEDMDMIPFM.InverseTransformPoint(main.transform.position).z >= 0f) ? 1 : (-1);
	}

	private static bool KOJMCGCKGAJ(Vector2 OPADFCOKLIM, float DHGMFPJDFNG, bool ONNHDJNINMJ, out Vector2 CGEDGHJHMLP, out float JOEDLJNLCOB)
	{
		CGEDGHJHMLP = OPADFCOKLIM;
		JOEDLJNLCOB = DHGMFPJDFNG;
		try
		{
			EFGLCGLPMEC.GCJGGINLNCM(EFGLCGLPMEC.AEJABBCCKBD(OPADFCOKLIM.x, OPADFCOKLIM.y, ONNHDJNINMJ, DHGMFPJDFNG), out var MDLJCPCEJCM, out var JNMGEKPDOCF, out var _, out JOEDLJNLCOB);
			CGEDGHJHMLP = new Vector2(MDLJCPCEJCM, JNMGEKPDOCF);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	public static bool GDALJEFHABG(uint IOFIAEPHKGL)
	{
		return Singleton<EFGLCGLPMEC>.Instance.BHFPCLOIOHM(IOFIAEPHKGL);
	}

	public JPFGGEFGCEG CPHAJOBJLKL(IHLIMPKMAMA DMLAAAJAFLL, uint FODFCDFMHCG)
	{
		StickerClickDragItem stickerClickDragItem = ALJKKFEFCCB.CGFCACLPGKN(DMLAAAJAFLL, FODFCDFMHCG, MEEDMDMIPFM);
		if (stickerClickDragItem == null)
		{
			return null;
		}
		Vector3 localScale = stickerClickDragItem.transform.localScale;
		string key = DMLAAAJAFLL.HGPIFEECAEE + ":" + DMLAAAJAFLL.LGANBHGNEGN + ":" + FODFCDFMHCG + ":" + localScale.ToString("R");
		if (!FHNALHEMJHI.TryGetValue(key, out (Vector4, float) value))
		{
			if (!KEPDAJMIIND(stickerClickDragItem.transform, out value.Item1, out value.Item2))
			{
				Debug.LogError("[FreeSticker] Missing or invalid rendered mesh bounds, configId=" + DMLAAAJAFLL.HGPIFEECAEE);
				EJLDJNIEGDA(stickerClickDragItem);
				return null;
			}
			FHNALHEMJHI.Add(key, value);
		}
		JPFGGEFGCEG jPFGGEFGCEG = new JPFGGEFGCEG
		{
			MFAEDABLJDB = stickerClickDragItem,
			HFMEINEPBBE = BNLNOMCKAEJ(DMLAAAJAFLL),
			DEBKMNALCHL = localScale,
			OMAMFKAPGKK = stickerClickDragItem.GMCPLFDMMKO("light_proble_refe"),
			ADFJIOPPCGK = new Vector2(value.Item1.x, value.Item1.y),
			AMKGLIJKAMN = new Vector2(value.Item1.z, value.Item1.w),
			EAEOCKOMKAO = value.Item2,
			MDOEPDEILIN = new FreeStickerPlacement
			{
				configId = DMLAAAJAFLL.HGPIFEECAEE,
				handmadeGuid = FODFCDFMHCG
			}
		};
		Items.Add(jPFGGEFGCEG);
		stickerClickDragItem.OJGBGBJAKBO += DLIBNOCIBNJ;
		jPFGGEFGCEG.KHHAIAPMDAF();
		return jPFGGEFGCEG;
	}

	public void DCEAPBACIGD(JPFGGEFGCEG OIAPNLFMIFI, float DHGMFPJDFNG)
	{
		if (OIAPNLFMIFI != null && OIAPNLFMIFI.CMGJMNLMCPC && HDPDHEEPPCE.KHJMECKLPGG(DHGMFPJDFNG))
		{
			OIAPNLFMIFI.MDOEPDEILIN.rotation = NAIBJLBFKPI(DHGMFPJDFNG);
			OIAPNLFMIFI.KHHAIAPMDAF();
			CFOHMHMEFEM();
		}
	}

	public bool AKDGPIDJFHN(JPFGGEFGCEG OIAPNLFMIFI, Vector2 OPADFCOKLIM, float DHGMFPJDFNG, bool ONNHDJNINMJ)
	{
		return JENIGPMEODA(OIAPNLFMIFI, OPADFCOKLIM, DHGMFPJDFNG, ONNHDJNINMJ) == null;
	}

	public bool ACLGIJCHDAB()
	{
		int num = 0;
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item.MDOEPDEILIN.handmadeGuid == 0 && ++num >= 512)
			{
				return false;
			}
		}
		return true;
	}

	private void DLDGJFIJEBG()
	{
		List<OCBCMFOBANC> list = new List<OCBCMFOBANC>();
		foreach (JPFGGEFGCEG item in Items)
		{
			Vector2 localPosition = item.MDOEPDEILIN.localPosition;
			item.MDOEPDEILIN.localPosition = HDPDHEEPPCE.NMOJPMHFEJO(localPosition, item.OIIJCLGOLKF, OCIPEFDNGOB);
			if (localPosition != item.MDOEPDEILIN.localPosition)
			{
				LIBPPNCJFJB = true;
			}
			item.KHHAIAPMDAF();
			list.Add(item.OIIJCLGOLKF);
		}
		HashSet<int> hashSet = HDPDHEEPPCE.ENFLGAFEDIP(list);
		for (int i = 0; i < Items.Count; i++)
		{
			if (!Items.get_Item(i).MFAEDABLJDB.IKFKMEDHPLI.JDEPGPMNDLF.Contains(FELJPPCKCLO) || !HDPDHEEPPCE.BPBGGLJHHIO(list.get_Item(i), OCIPEFDNGOB, Bans))
			{
				hashSet.Add(i);
			}
		}
		for (int num = Items.Count - 1; num >= 0; num--)
		{
			if (hashSet.Contains(num))
			{
				BPHECINOEEH(Items.get_Item(num));
			}
		}
	}

	private static void EJLDJNIEGDA(StickerClickDragItem MPAEEPBKAFK)
	{
		if (!(MPAEEPBKAFK == null))
		{
			MPAEEPBKAFK.IJDLJALCAIJ();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MPAEEPBKAFK.gameObject);
		}
	}

	public void NLEOJKAIKEF(JPFGGEFGCEG AEGBDPPNNHC)
	{
		if (AEGBDPPNNHC != null && !(MEEDMDMIPFM == null))
		{
			bool flag = OONOPAJNACL != null && OONOPAJNACL.JKJPIGNMGBG && !HDPDHEEPPCE.BPBGGLJHHIO(AEGBDPPNNHC.OIIJCLGOLKF, OCIPEFDNGOB, Bans);
			AEGBDPPNNHC.NKHJDBBCCPL = DHBBHDFGAON() * (flag ? 0.09f : 0.0001f);
			AEGBDPPNNHC.KHHAIAPMDAF();
		}
	}

	private void NIKLLIGAHJH()
	{
		bool flag = KIMADDDMHNJ.Count != Items.Count;
		if (!flag)
		{
			foreach (JPFGGEFGCEG item in Items)
			{
				if (!KIMADDDMHNJ.TryGetValue(item, out (Vector2, float, bool, bool, bool) value) || !value.Equals(FCCPKIJCOKE(item)))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		KIMADDDMHNJ.Clear();
		GHPFBBIOBKL.Clear();
		foreach (JPFGGEFGCEG item2 in Items)
		{
			KIMADDDMHNJ.Add(item2, FCCPKIJCOKE(item2));
			if (item2.CMGJMNLMCPC && !AKDGPIDJFHN(item2, item2.MDOEPDEILIN.localPosition, item2.MDOEPDEILIN.rotation, item2.MDOEPDEILIN.mirror))
			{
				GHPFBBIOBKL.Add(item2);
			}
		}
	}

	public void COFPBKOCJDD(JPFGGEFGCEG AEGBDPPNNHC)
	{
		if (AEGBDPPNNHC == null || MEEDMDMIPFM == null)
		{
			return;
		}
		CDNPHHKFEMD();
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item.CMGJMNLMCPC || item == AEGBDPPNNHC)
			{
				item.NKHJDBBCCPL = 0f;
				item.KHHAIAPMDAF();
			}
		}
		PJCPKEFNPKK = AEGBDPPNNHC;
		KOINHLDHAEH(AEGBDPPNNHC);
		NLEOJKAIKEF(AEGBDPPNNHC);
	}

	public void BPHECINOEEH(JPFGGEFGCEG OIAPNLFMIFI)
	{
		if (!Items.Remove(OIAPNLFMIFI))
		{
			return;
		}
		CDNPHHKFEMD();
		OIAPNLFMIFI.MFAEDABLJDB.OJGBGBJAKBO -= DLIBNOCIBNJ;
		if (OIAPNLFMIFI.CMGJMNLMCPC && CKGOHEAIACG.FFFFOCIJAFN(OIAPNLFMIFI.MFAEDABLJDB.IKFKMEDHPLI.PAPJDGEPNMB))
		{
			Singleton<EFGLCGLPMEC>.Instance.DDMDDJAJIKN(OIAPNLFMIFI.MDOEPDEILIN.configId, OIAPNLFMIFI.MDOEPDEILIN.handmadeGuid);
		}
		if (OIAPNLFMIFI.JJIPNCPLCCK != null)
		{
			if (DMHAACOKDFA.TryGetValue(OIAPNLFMIFI.JJIPNCPLCCK, out var value))
			{
				UnityEngine.Object.Destroy(value);
				DMHAACOKDFA.Remove(OIAPNLFMIFI.JJIPNCPLCCK);
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OIAPNLFMIFI.JJIPNCPLCCK);
		}
		bool cMGJMNLMCPC = OIAPNLFMIFI.CMGJMNLMCPC;
		EJLDJNIEGDA(OIAPNLFMIFI.MFAEDABLJDB);
		if (cMGJMNLMCPC)
		{
			CFOHMHMEFEM();
		}
	}

	private void CECLIIFEOHK(GameObject GMMOMGEMNBG, OCBCMFOBANC DFADCJIPDON, float KABDNJFGKME)
	{
		MeshFilter component = GMMOMGEMNBG.transform.Find("Root/ImgBg").GetComponent<MeshFilter>();
		if (DFADCJIPDON.HFMEINEPBBE == COAFAECBGHI.Circle && FHCBENPFAKI == null)
		{
			Vector3[] array = new Vector3[65];
			Vector2[] array2 = new Vector2[65];
			int[] array3 = new int[192];
			array2[0] = Vector2.one * 0.5f;
			bool flag = HMJLPNKCGND.normals.Length == 0 || HMJLPNKCGND.normals[0].z > 0f;
			for (int i = 0; i < 64; i++)
			{
				float f = (float)i * (float)Math.PI * 2f / 64f;
				array[i + 1] = new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0f) * 0.5f;
				array2[i + 1] = (Vector2)array[i + 1] + Vector2.one * 0.5f;
				array3[i * 3] = 0;
				array3[i * 3 + 1] = (flag ? (i + 1) : ((i + 1) % 64 + 1));
				array3[i * 3 + 2] = (flag ? ((i + 1) % 64 + 1) : (i + 1));
			}
			FHCBENPFAKI = new Mesh
			{
				name = "FreeStickerCircleFeedback",
				vertices = array,
				uv = array2,
				triangles = array3
			};
			FHCBENPFAKI.RecalculateNormals();
			FHCBENPFAKI.RecalculateBounds();
		}
		component.sharedMesh = ((DFADCJIPDON.HFMEINEPBBE == COAFAECBGHI.Circle) ? FHCBENPFAKI : HMJLPNKCGND);
		Rect rect = NOKBGPBFBLG(DFADCJIPDON.KLHFEKGGHDN, KABDNJFGKME);
		GMMOMGEMNBG.transform.localPosition = new Vector3(rect.center.x, rect.center.y, KABDNJFGKME);
		GMMOMGEMNBG.transform.localScale = new Vector3(rect.width / IHNMPKBNKHE.x, rect.height / IHNMPKBNKHE.y, 1f);
	}

	private void KOINHLDHAEH(JPFGGEFGCEG AEGBDPPNNHC)
	{
		KEECMICBDKI(Items, AEGBDPPNNHC, ADFIIDDMOOC);
	}

	public static IDisposable FKEACONDNNL(List<JPFGGEFGCEG> FJCKKPPFOEF)
	{
		return new HIDKKCNLMNA(FJCKKPPFOEF);
	}

	public COAFAECBGHI BNLNOMCKAEJ(IHLIMPKMAMA DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.PAPJDGEPNMB == 2 || DMLAAAJAFLL.CGCDEOAOIAO)
		{
			return COAFAECBGHI.Aabb;
		}
		return COAFAECBGHI.Circle;
	}

	private bool HMCCOLLKFKE(JPFGGEFGCEG OIAPNLFMIFI, Vector2 OPADFCOKLIM, out Vector2 CGEDGHJHMLP)
	{
		IEIFCHLBJDH CS_0024_003C_003E8__locals8 = new IEIFCHLBJDH();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals8.angle = NAIBJLBFKPI(CS_0024_003C_003E8__locals8.item.MDOEPDEILIN.rotation);
		return HDPDHEEPPCE.DHDKHEFJBMC(OPADFCOKLIM, (Vector2 candidate) => CS_0024_003C_003E8__locals8._003C_003E4__this.AKDGPIDJFHN(CS_0024_003C_003E8__locals8.item, candidate, CS_0024_003C_003E8__locals8.angle, CS_0024_003C_003E8__locals8.item.MDOEPDEILIN.mirror), out CGEDGHJHMLP);
	}

	public void JFMHFAMPINL(FreeStickerLayout AFCNNBHAJKO)
	{
		if (!AFFJPPPMDLD || AFCNNBHAJKO == null)
		{
			throw new InvalidOperationException("Missing saved wall layout.");
		}
		OHOOKIMPANP(AFCNNBHAJKO);
		FCNEMOKDLMN = AFCNNBHAJKO;
		OPCJILHKPMM = AFCNNBHAJKO.backgroundId;
		CFOHMHMEFEM();
	}

	private static int JHAGFILHMOJ(JPFGGEFGCEG OIAPNLFMIFI, int HKAOAFCKCIP, Dictionary<Renderer, CGMPBHGGADB> NDKKNCMCIGD)
	{
		HBEIFILFMIN CS_0024_003C_003E8__locals4 = new HBEIFILFMIN();
		CS_0024_003C_003E8__locals4.item = OIAPNLFMIFI;
		List<Renderer> list = new List<Renderer>();
		Renderer[] array = CS_0024_003C_003E8__locals4.item.KOGDDPLFAPL;
		foreach (Renderer renderer in array)
		{
			if (renderer != null)
			{
				list.Add(renderer);
			}
		}
		list.Sort((Renderer a, Renderer b) =>
		{
			int num = SortingLayer.GetLayerValueFromID(a.sortingLayerID).CompareTo(SortingLayer.GetLayerValueFromID(b.sortingLayerID));
			if (num == 0)
			{
				num = a.sortingOrder.CompareTo(b.sortingOrder);
			}
			if (num == 0)
			{
				num = DHLCBBNKEIC(a).CompareTo(DHLCBBNKEIC(b));
			}
			return (num != 0) ? num : Array.IndexOf(CS_0024_003C_003E8__locals4.item.KOGDDPLFAPL, a).CompareTo(Array.IndexOf(CS_0024_003C_003E8__locals4.item.KOGDDPLFAPL, b));
		});
		foreach (Renderer item in list)
		{
			NDKKNCMCIGD.Add(item, new CGMPBHGGADB(item, HKAOAFCKCIP++));
		}
		return HKAOAFCKCIP;
	}

	private FreeStickerLayout HOFPLFPNJKJ(bool BFDICLEHPPO)
	{
		if (!AFFJPPPMDLD)
		{
			throw new InvalidOperationException("Wall is not ready.");
		}
		FreeStickerLayout freeStickerLayout = new FreeStickerLayout
		{
			furnitureId = ALJKKFEFCCB.FCPGFIFHLFO,
			backgroundId = PMPBDDFOKEE,
			size = OCIPEFDNGOB
		};
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item.CMGJMNLMCPC)
			{
				if (BFDICLEHPPO && !AKDGPIDJFHN(item, item.MDOEPDEILIN.localPosition, item.MDOEPDEILIN.rotation, item.MDOEPDEILIN.mirror))
				{
					throw new InvalidOperationException("Cannot export an invalid placement.");
				}
				freeStickerLayout.placements.Add(new FreeStickerPlacement
				{
					configId = item.MDOEPDEILIN.configId,
					handmadeGuid = item.MDOEPDEILIN.handmadeGuid,
					localPosition = item.MDOEPDEILIN.localPosition,
					rotation = item.MDOEPDEILIN.rotation,
					mirror = item.MDOEPDEILIN.mirror
				});
			}
		}
		return freeStickerLayout;
	}

	private void EFDKDMJCMGH(FreeStickerLayout AFCNNBHAJKO, bool PMMJJBGHACL = false)
	{
		NIJCKENBIHJ();
		foreach (FreeStickerPlacement placement in AFCNNBHAJKO.placements)
		{
			if (placement == null)
			{
				throw new InvalidOperationException("Missing placement.");
			}
			IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(placement.configId);
			if (dataById == null || (!PMMJJBGHACL && !MGNHEFDOHCB(dataById, placement.handmadeGuid)))
			{
				throw new InvalidOperationException("Unavailable sticker.");
			}
			JPFGGEFGCEG jPFGGEFGCEG = CPHAJOBJLKL(dataById, placement.handmadeGuid);
			if (jPFGGEFGCEG == null)
			{
				throw new InvalidOperationException("Missing geometry.");
			}
			if (!PMMJJBGHACL && (!HDPDHEEPPCE.KHJMECKLPGG(placement.rotation) || (jPFGGEFGCEG.HFMEINEPBBE == COAFAECBGHI.Aabb && Mathf.Abs(Mathf.DeltaAngle(placement.rotation, Mathf.Round(placement.rotation / 90f) * 90f)) > 0.001f) || ((dataById.ONNHDJNINMJ || dataById.GBPGEPLGCIK) && placement.mirror)))
			{
				throw new InvalidOperationException("Invalid transform.");
			}
			jPFGGEFGCEG.MDOEPDEILIN.localPosition = placement.localPosition;
			jPFGGEFGCEG.MDOEPDEILIN.rotation = (PMMJJBGHACL ? placement.rotation : Mathf.Repeat(placement.rotation, 360f));
			jPFGGEFGCEG.MDOEPDEILIN.mirror = placement.mirror;
			if (PMMJJBGHACL)
			{
				NEJOLJPDODD(jPFGGEFGCEG);
			}
			else if (!COAJIAIFHLN(jPFGGEFGCEG))
			{
				throw new InvalidOperationException("Invalid placement.");
			}
		}
		if (AFCNNBHAJKO.backgroundId != PMPBDDFOKEE && AFCNNBHAJKO.backgroundId != OPCJILHKPMM)
		{
			throw new InvalidOperationException("Select background through the editor UI.");
		}
		PMPBDDFOKEE = AFCNNBHAJKO.backgroundId;
		ALJKKFEFCCB.AEPHKJEPMDL(PMPBDDFOKEE);
		CFOHMHMEFEM();
	}

	public Vector2 BCBJBHOCOKG(JPFGGEFGCEG OIAPNLFMIFI, Vector2 OPADFCOKLIM)
	{
		FCOELHIJKCE CS_0024_003C_003E8__locals9 = new FCOELHIJKCE();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.item = OIAPNLFMIFI;
		AKGMAKLPCAI.Clear();
		foreach (JPFGGEFGCEG item in Items)
		{
			if (item != CS_0024_003C_003E8__locals9.item && item.CMGJMNLMCPC)
			{
				AKGMAKLPCAI.Add(item.OIIJCLGOLKF);
			}
		}
		Vector2 vector = HDPDHEEPPCE.BCBJBHOCOKG(OPADFCOKLIM, CS_0024_003C_003E8__locals9.item.LJKPONAPCDD(OPADFCOKLIM, CS_0024_003C_003E8__locals9.item.MDOEPDEILIN.rotation, CS_0024_003C_003E8__locals9.item.MDOEPDEILIN.mirror), OCIPEFDNGOB, AKGMAKLPCAI, Mathf.Max(0f, snapThreshold), (Vector2 p) => CS_0024_003C_003E8__locals9._003C_003E4__this.HMCCOLLKFKE(CS_0024_003C_003E8__locals9.item, p, out var _), Bans);
		if (!HMCCOLLKFKE(CS_0024_003C_003E8__locals9.item, vector, out var CGEDGHJHMLP))
		{
			return vector;
		}
		return CGEDGHJHMLP;
	}

	private void OnDestroy()
	{
		if (NIHCCDEGHHE)
		{
			CIHOBLAFLGL();
		}
	}

	private GameObject GKOKICMPMCB(string LOFOELMBDBM)
	{
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/Handmade/HandmadeBoxItem.prefab");
		if (gameObject == null)
		{
			NJMEJLGECAH = true;
			Debug.LogError("[FreeSticker] Missing conflict background prefab.");
			return null;
		}
		gameObject.transform.SetParent(MEEDMDMIPFM, worldPositionStays: false);
		gameObject.name = LOFOELMBDBM;
		MeshFilter component = gameObject.transform.Find("Root/ImgBg").GetComponent<MeshFilter>();
		HMJLPNKCGND = component.sharedMesh;
		Vector3 vector = (gameObject.transform.worldToLocalMatrix * component.transform.localToWorldMatrix).MultiplyVector(component.sharedMesh.bounds.size);
		IHNMPKBNKHE = new Vector2(Mathf.Abs(vector.x), Mathf.Abs(vector.y));
		Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
		componentInChildren.keepAnimatorControllerStateOnDisable = true;
		componentInChildren.enabled = false;
		MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
		foreach (MeshRenderer obj in componentsInChildren)
		{
			obj.enabled = obj.gameObject == component.gameObject;
		}
		Material material = new Material(component.GetComponent<MeshRenderer>().sharedMaterial);
		DMHAACOKDFA.Add(gameObject, material);
		component.GetComponent<MeshRenderer>().sharedMaterial = material;
		BILOHIIDDFO(gameObject, LOILLEENKPO: false);
		return gameObject;
	}

	public void FDJGLPPONLL(OCBCMFOBANC? DFADCJIPDON, bool LOILLEENKPO = false, JPFGGEFGCEG AEGBDPPNNHC = null)
	{
		if (!DFADCJIPDON.HasValue || MEEDMDMIPFM == null)
		{
			if (PJCPKEFNPKK != null || MEEDMDMIPFM == null)
			{
				CDNPHHKFEMD();
			}
			if (GFCNFNCDDDP != null)
			{
				GFCNFNCDDDP.SetActive(value: false);
			}
		}
		else
		{
			if (NJMEJLGECAH)
			{
				return;
			}
			if (AEGBDPPNNHC != null && AEGBDPPNNHC != PJCPKEFNPKK)
			{
				COFPBKOCJDD(AEGBDPPNNHC);
			}
			bool flag = GFCNFNCDDDP == null || !GFCNFNCDDDP.activeSelf;
			if (GFCNFNCDDDP == null)
			{
				GFCNFNCDDDP = GKOKICMPMCB("FreeStickerPlacementBackground");
				if (GFCNFNCDDDP == null)
				{
					return;
				}
			}
			if (!GFCNFNCDDDP.activeSelf)
			{
				GFCNFNCDDDP.SetActive(value: true);
			}
			float num = DHBBHDFGAON() * 5E-05f;
			float kABDNJFGKME = ((AEGBDPPNNHC != null) ? (AEGBDPPNNHC.NKHJDBBCCPL - num) : num);
			CECLIIFEOHK(GFCNFNCDDDP, DFADCJIPDON.Value, kABDNJFGKME);
			DKBOJOPOLGE(GFCNFNCDDDP, AEGBDPPNNHC);
			if (flag || PIBLFJMMDCD != LOILLEENKPO)
			{
				BILOHIIDDFO(GFCNFNCDDDP, LOILLEENKPO);
				PIBLFJMMDCD = LOILLEENKPO;
			}
		}
	}
}
