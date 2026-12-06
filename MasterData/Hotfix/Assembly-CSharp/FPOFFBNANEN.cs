using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommonFrameWork;
using LogEngine;

public class FPOFFBNANEN : IHOGLENNNDM
{
	public override string IGKPPHCOPJM(ALMDPHINCBM KAPIMGHLKFL)
	{
		AACKFODDAAE aACKFODDAAE = KAPIMGHLKFL.DOFHAFPMKOG;
		BIPIHHMNNAA bIPIHHMNNAA = KAPIMGHLKFL.IOCNFGLPKME;
		int num = KAPIMGHLKFL.HCMGLKPJBFK;
		if (aACKFODDAAE.GBOBCLFGJMH.Count > 0)
		{
			int num2 = 0;
			char[] array = bIPIHHMNNAA.FCMKJABEDAA.EFBNCCHMFCE.ToCharArray();
			foreach (char c in array)
			{
				if (c.Equals('{'))
				{
					num2++;
				}
			}
			object[] args;
			if (num2 != aACKFODDAAE.GBOBCLFGJMH.Count)
			{
				LoggerHelper.Error("占位符数量与服务器参数不符！邮件内容：" + bIPIHHMNNAA.FCMKJABEDAA.EFBNCCHMFCE);
				if (num2 > 0)
				{
					string[] array2 = new string[num2];
					string format = JPKBLHJDOAI.MEKONCAOKFG(bIPIHHMNNAA.FCMKJABEDAA);
					args = array2;
					return string.Format(format, args);
				}
				return bIPIHHMNNAA.FCMKJABEDAA.EFBNCCHMFCE;
			}
			string[] array3 = new string[aACKFODDAAE.GBOBCLFGJMH.Count];
			for (int j = 0; j < aACKFODDAAE.GBOBCLFGJMH.Count; j++)
			{
				LJOCJPFGOHP lJOCJPFGOHP = aACKFODDAAE.GBOBCLFGJMH[j];
				switch (lJOCJPFGOHP.LGIKIKHMCCN)
				{
				case LJOCJPFGOHP.FGMFACLMDNO.None:
					array3[j] = string.Empty;
					break;
				case LJOCJPFGOHP.FGMFACLMDNO.Player:
					array3[j] = Singleton<AccountNetCmdHandler>.Instance.GetName();
					break;
				case LJOCJPFGOHP.FGMFACLMDNO.Product:
				{
					uint num4 = lJOCJPFGOHP.NGOFOILKMMH.FPLAAHCJOOB;
					KHODDFICOIP dataById = LKPKEOCIFAI.AILKEALDOHG.GetDataById(num4);
					array3[j] = ((dataById == null) ? string.Empty : dataById.LOFOELMBDBM);
					break;
				}
				case LJOCJPFGOHP.FGMFACLMDNO.Level:
					array3[j] = Singleton<IPEDFCLPJCD>.Instance.ELDHIKJAECJ(lJOCJPFGOHP.CBLHHMLLKCE.KJCIKGFCDEP);
					break;
				case LJOCJPFGOHP.FGMFACLMDNO.Activity:
				{
					IONLBPFBHCB dataById3 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(lJOCJPFGOHP.JEDGIMGJCPF.HADLJHNHFNC);
					array3[j] = ((dataById3 == null) ? string.Empty : dataById3.LOFOELMBDBM.EFBNCCHMFCE);
					break;
				}
				case LJOCJPFGOHP.FGMFACLMDNO.Time:
				{
					DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(lJOCJPFGOHP.FJGEBJEBPJG.DBOAIMJEDHB);
					array3[j] = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(270000), dateTime.Year.ToString(), dateTime.Month.ToString(), dateTime.Day.ToString(), dateTime.Hour.ToString(), dateTime.Minute.ToString());
					break;
				}
				case LJOCJPFGOHP.FGMFACLMDNO.Number:
					array3[j] = lJOCJPFGOHP.PCHJHNEAPGG.DLNMMODBIIJ.ToString();
					break;
				case LJOCJPFGOHP.FGMFACLMDNO.Store:
				{
					uint num5 = lJOCJPFGOHP.AOMCNIGLHCH.NGLFBDAEJCB;
					KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(num5);
					array3[j] = ((dataById2 == null) ? string.Empty : dataById2.LOFOELMBDBM.EFBNCCHMFCE);
					break;
				}
				case LJOCJPFGOHP.FGMFACLMDNO.StoreDesc:
				{
					StringBuilder stringBuilder = new StringBuilder();
					List<(uint, uint)> list = new List<(uint, uint)>();
					uint num7 = 10u;
					uint num8 = 11u;
					lJOCJPFGOHP.ILCPLOBEBAO.OLDCFFCHHMK.TryGetValue(num7, out var value);
					lJOCJPFGOHP.ILCPLOBEBAO.OLDCFFCHHMK.TryGetValue(num8, out var value2);
					if (value + value2 != 0)
					{
						list.Add((num7, value + value2));
					}
					foreach (KeyValuePair<uint, uint> item in lJOCJPFGOHP.ILCPLOBEBAO.OLDCFFCHHMK)
					{
						uint key = item.Key;
						if (key != num7 && key != num8)
						{
							list.Add((key, item.Value));
						}
					}
					List<(uint, uint)> list2 = (from x in list
						orderby HOMJKCMHFCE.OMFPOKKFHHO(x.Item1).IILPPJKCLIO descending, x.Item1
						select x).ToList();
					for (int num9 = 0; num9 < list2.Count; num9++)
					{
						OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(list2.get_Item(num9).Item1);
						stringBuilder.Append($"{oIJFLKHENML.MOLMKCBPIAH.EFBNCCHMFCE}x{list2.get_Item(num9).Item2}、");
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Length--;
					}
					array3[j] = stringBuilder.ToString();
					break;
				}
				case LJOCJPFGOHP.FGMFACLMDNO.WorldBossRank:
					if (lJOCJPFGOHP.FBKKAOGNIKF.IILPPJKCLIO != 0 && lJOCJPFGOHP.FBKKAOGNIKF.IILPPJKCLIO <= LKPKEOCIFAI.OIMAKIHDIPN.HGGHMBJJJKG)
					{
						array3[j] = HOMJKCMHFCE.OEFJKLGKDEC(570107, lJOCJPFGOHP.FBKKAOGNIKF.IILPPJKCLIO);
					}
					else
					{
						array3[j] = HOMJKCMHFCE.OEFJKLGKDEC(570108, lJOCJPFGOHP.FBKKAOGNIKF.MCGNBCBJBIM);
					}
					break;
				case LJOCJPFGOHP.FGMFACLMDNO.WorldBossGun:
				{
					uint num6 = lJOCJPFGOHP.IDDDIIGPMJD.NHDMAFCHFIK;
					MBMALCLKELO dataById4 = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num6);
					array3[j] = dataById4.LOFOELMBDBM.EFBNCCHMFCE;
					break;
				}
				case LJOCJPFGOHP.FGMFACLMDNO.WorldBossGunRank:
					array3[j] = lJOCJPFGOHP.LHFACBJPFCK.IMMGCMOLODJ.ToString();
					break;
				case LJOCJPFGOHP.FGMFACLMDNO.EndlessTowerRank:
					if (lJOCJPFGOHP.JHONGOEEMCL.AHLAFIEFBED == 1)
					{
						array3[j] = HOMJKCMHFCE.OEFJKLGKDEC(597023, lJOCJPFGOHP.JHONGOEEMCL.IILPPJKCLIO);
					}
					else
					{
						uint num3 = ((lJOCJPFGOHP.JHONGOEEMCL.IILPPJKCLIO >= 90) ? 90u : lJOCJPFGOHP.JHONGOEEMCL.IILPPJKCLIO);
						array3[j] = HOMJKCMHFCE.OEFJKLGKDEC(597022, num3);
					}
					break;
				default:
					array3[j] = string.Empty;
					break;
				}
			}
			string format2 = JPKBLHJDOAI.MEKONCAOKFG(bIPIHHMNNAA.FCMKJABEDAA);
			args = array3;
			return string.Format(format2, args);
		}
		if (num != 0 && aACKFODDAAE.NLCEOGLCJCH != MACHNDJCPKC.SystemGroup)
		{
			string[] array4 = KAPIMGHLKFL.IHOHLPGMLLH;
			if (num == 10005)
			{
				if (array4.Length == 2)
				{
					uint num10 = uint.Parse(array4[0]);
					string arg = DKPKAKAEJLO.ODOGCFLNIEM(long.Parse(array4[1])).ToString("yyyy-MM-dd HH:mm:ss");
					IONLBPFBHCB dataById5 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(num10);
					return string.Format(JPKBLHJDOAI.MEKONCAOKFG(bIPIHHMNNAA.FCMKJABEDAA), dataById5.LOFOELMBDBM.EFBNCCHMFCE, arg);
				}
				return string.Empty;
			}
			int num11 = 0;
			char[] array = bIPIHHMNNAA.FCMKJABEDAA.EFBNCCHMFCE.ToCharArray();
			foreach (char c2 in array)
			{
				if (c2.Equals('{'))
				{
					num11++;
				}
			}
			if (num11 != array4.Length)
			{
				LoggerHelper.Error("占位符数量与服务器参数不符！邮件内容：" + bIPIHHMNNAA.FCMKJABEDAA.EFBNCCHMFCE);
				return string.Empty;
			}
			string format3 = JPKBLHJDOAI.MEKONCAOKFG(bIPIHHMNNAA.FCMKJABEDAA);
			object[] args = array4;
			return string.Format(format3, args);
		}
		return aACKFODDAAE.NGKDJOAJPGD;
	}
}
