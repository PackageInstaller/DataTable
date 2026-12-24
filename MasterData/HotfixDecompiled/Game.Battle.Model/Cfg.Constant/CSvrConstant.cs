namespace Cfg.Constant
{
	public sealed class CSvrConstant : IMessage<CSvrConstant>, IMessage, IEquatable<CSvrConstant>, IDeepCloneable<CSvrConstant>, IBufferMessage
	{
		private static readonly MessageParser<CSvrConstant> _parser = new MessageParser<CSvrConstant>(() => new CSvrConstant());

		private UnknownFieldSet _unknownFields;

		public const int IDIPMAILSENDERFieldNumber = 1;

		private string iDIPMAILSENDER_ = "";

		public const int IDIPMAILADDRESSFieldNumber = 2;

		private string iDIPMAILADDRESS_ = "";

		public const int IDIPMAILAQSENDERFieldNumber = 3;

		private string iDIPMAILAQSENDER_ = "";

		public const int IDIPMAILAQADDRESSFieldNumber = 4;

		private string iDIPMAILAQADDRESS_ = "";

		public const int ITEMBAGFULLMAILTITLEFieldNumber = 5;

		private string iTEMBAGFULLMAILTITLE_ = "";

		public const int ITEMBAGFULLMAILCONTENTFieldNumber = 6;

		private string iTEMBAGFULLMAILCONTENT_ = "";

		public const int DAILYCLEARHOURFieldNumber = 7;

		private int dAILYCLEARHOUR_;

		public const int DAILYCLEARMINFieldNumber = 8;

		private int dAILYCLEARMIN_;

		public const int WEEKCLEARDAYFieldNumber = 9;

		private int wEEKCLEARDAY_;

		public const int WEEKCLEARHOURFieldNumber = 10;

		private int wEEKCLEARHOUR_;

		public const int WEEKCLEARMINFieldNumber = 11;

		private int wEEKCLEARMIN_;

		public const int SECSCENEIDDanmakuFieldNumber = 12;

		private int sECSCENEIDDanmaku_;

		public const int SECSCENEIDPrivateChatFieldNumber = 13;

		private int sECSCENEIDPrivateChat_;

		public const int SECSCENEIDCreatNameFieldNumber = 14;

		private int sECSCENEIDCreatName_;

		public const int SECSCENEIDRenameFieldNumber = 15;

		private int sECSCENEIDRename_;

		public const int SECSCENEIDCreatTeamTipsFieldNumber = 16;

		private int sECSCENEIDCreatTeamTips_;

		public const int SECSCENEIDRenameTeamTipsFieldNumber = 17;

		private int sECSCENEIDRenameTeamTips_;

		public const int SECSCENEIDACTSendBlessFieldNumber = 18;

		private int sECSCENEIDACTSendBless_;

		public const int BANLOGINMSGFieldNumber = 19;

		private string bANLOGINMSG_ = "";

		public const int BANLOGINFOREVERMSGFieldNumber = 20;

		private string bANLOGINFOREVERMSG_ = "";

		public const int BANCHANGEROLENAMEMSGFieldNumber = 21;

		private string bANCHANGEROLENAMEMSG_ = "";

		public const int BANCHANGEROLENAMEFOREVERFieldNumber = 22;

		private string bANCHANGEROLENAMEFOREVER_ = "";

		public const int MATCHARENASEARCHWINPERCENTCOUNTFieldNumber = 23;

		private int mATCHARENASEARCHWINPERCENTCOUNT_;

		public const int MATCHARENAMATCHCOUNTEVERYLOOPFieldNumber = 24;

		private int mATCHARENAMATCHCOUNTEVERYLOOP_;

		public const int MATCHINITMATCHSCOREFieldNumber = 25;

		private int mATCHINITMATCHSCORE_;

		public const int ACTREWARDMAILTEMPLATEIDFieldNumber = 26;

		private int aCTREWARDMAILTEMPLATEID_;

		public const int DELAYSHOWSTREAMERSTATUSMINFieldNumber = 27;

		private int dELAYSHOWSTREAMERSTATUSMIN_;

		public const int DELAYSHOWSTREAMERSTATUSMAXFieldNumber = 28;

		private int dELAYSHOWSTREAMERSTATUSMAX_;

		public const int VIDEODEFAULTSECRETKEYFieldNumber = 29;

		private string vIDEODEFAULTSECRETKEY_ = "";

		public const int LADDERBEGINHOURFieldNumber = 30;

		private int lADDERBEGINHOUR_;

		public const int LADDERENDHOURFieldNumber = 31;

		private int lADDERENDHOUR_;

		[DebuggerNonUserCode]
		public static MessageParser<CSvrConstant> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgConstantReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSvrConstant.Descriptor;

		[DebuggerNonUserCode]
		public string IDIPMAILSENDER
		{
			get
			{
				return iDIPMAILSENDER_;
			}
			set
			{
				iDIPMAILSENDER_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string IDIPMAILADDRESS
		{
			get
			{
				return iDIPMAILADDRESS_;
			}
			set
			{
				iDIPMAILADDRESS_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string IDIPMAILAQSENDER
		{
			get
			{
				return iDIPMAILAQSENDER_;
			}
			set
			{
				iDIPMAILAQSENDER_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string IDIPMAILAQADDRESS
		{
			get
			{
				return iDIPMAILAQADDRESS_;
			}
			set
			{
				iDIPMAILAQADDRESS_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string ITEMBAGFULLMAILTITLE
		{
			get
			{
				return iTEMBAGFULLMAILTITLE_;
			}
			set
			{
				iTEMBAGFULLMAILTITLE_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string ITEMBAGFULLMAILCONTENT
		{
			get
			{
				return iTEMBAGFULLMAILCONTENT_;
			}
			set
			{
				iTEMBAGFULLMAILCONTENT_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int DAILYCLEARHOUR
		{
			get
			{
				return dAILYCLEARHOUR_;
			}
			set
			{
				dAILYCLEARHOUR_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DAILYCLEARMIN
		{
			get
			{
				return dAILYCLEARMIN_;
			}
			set
			{
				dAILYCLEARMIN_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WEEKCLEARDAY
		{
			get
			{
				return wEEKCLEARDAY_;
			}
			set
			{
				wEEKCLEARDAY_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WEEKCLEARHOUR
		{
			get
			{
				return wEEKCLEARHOUR_;
			}
			set
			{
				wEEKCLEARHOUR_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WEEKCLEARMIN
		{
			get
			{
				return wEEKCLEARMIN_;
			}
			set
			{
				wEEKCLEARMIN_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SECSCENEIDDanmaku
		{
			get
			{
				return sECSCENEIDDanmaku_;
			}
			set
			{
				sECSCENEIDDanmaku_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SECSCENEIDPrivateChat
		{
			get
			{
				return sECSCENEIDPrivateChat_;
			}
			set
			{
				sECSCENEIDPrivateChat_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SECSCENEIDCreatName
		{
			get
			{
				return sECSCENEIDCreatName_;
			}
			set
			{
				sECSCENEIDCreatName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SECSCENEIDRename
		{
			get
			{
				return sECSCENEIDRename_;
			}
			set
			{
				sECSCENEIDRename_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SECSCENEIDCreatTeamTips
		{
			get
			{
				return sECSCENEIDCreatTeamTips_;
			}
			set
			{
				sECSCENEIDCreatTeamTips_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SECSCENEIDRenameTeamTips
		{
			get
			{
				return sECSCENEIDRenameTeamTips_;
			}
			set
			{
				sECSCENEIDRenameTeamTips_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SECSCENEIDACTSendBless
		{
			get
			{
				return sECSCENEIDACTSendBless_;
			}
			set
			{
				sECSCENEIDACTSendBless_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string BANLOGINMSG
		{
			get
			{
				return bANLOGINMSG_;
			}
			set
			{
				bANLOGINMSG_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string BANLOGINFOREVERMSG
		{
			get
			{
				return bANLOGINFOREVERMSG_;
			}
			set
			{
				bANLOGINFOREVERMSG_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string BANCHANGEROLENAMEMSG
		{
			get
			{
				return bANCHANGEROLENAMEMSG_;
			}
			set
			{
				bANCHANGEROLENAMEMSG_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string BANCHANGEROLENAMEFOREVER
		{
			get
			{
				return bANCHANGEROLENAMEFOREVER_;
			}
			set
			{
				bANCHANGEROLENAMEFOREVER_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int MATCHARENASEARCHWINPERCENTCOUNT
		{
			get
			{
				return mATCHARENASEARCHWINPERCENTCOUNT_;
			}
			set
			{
				mATCHARENASEARCHWINPERCENTCOUNT_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MATCHARENAMATCHCOUNTEVERYLOOP
		{
			get
			{
				return mATCHARENAMATCHCOUNTEVERYLOOP_;
			}
			set
			{
				mATCHARENAMATCHCOUNTEVERYLOOP_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MATCHINITMATCHSCORE
		{
			get
			{
				return mATCHINITMATCHSCORE_;
			}
			set
			{
				mATCHINITMATCHSCORE_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ACTREWARDMAILTEMPLATEID
		{
			get
			{
				return aCTREWARDMAILTEMPLATEID_;
			}
			set
			{
				aCTREWARDMAILTEMPLATEID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DELAYSHOWSTREAMERSTATUSMIN
		{
			get
			{
				return dELAYSHOWSTREAMERSTATUSMIN_;
			}
			set
			{
				dELAYSHOWSTREAMERSTATUSMIN_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DELAYSHOWSTREAMERSTATUSMAX
		{
			get
			{
				return dELAYSHOWSTREAMERSTATUSMAX_;
			}
			set
			{
				dELAYSHOWSTREAMERSTATUSMAX_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string VIDEODEFAULTSECRETKEY
		{
			get
			{
				return vIDEODEFAULTSECRETKEY_;
			}
			set
			{
				vIDEODEFAULTSECRETKEY_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int LADDERBEGINHOUR
		{
			get
			{
				return lADDERBEGINHOUR_;
			}
			set
			{
				lADDERBEGINHOUR_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LADDERENDHOUR
		{
			get
			{
				return lADDERENDHOUR_;
			}
			set
			{
				lADDERENDHOUR_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CSvrConstant()
		{
		}

		[DebuggerNonUserCode]
		public CSvrConstant(CSvrConstant other)
			: this()
		{
			iDIPMAILSENDER_ = other.iDIPMAILSENDER_;
			iDIPMAILADDRESS_ = other.iDIPMAILADDRESS_;
			iDIPMAILAQSENDER_ = other.iDIPMAILAQSENDER_;
			iDIPMAILAQADDRESS_ = other.iDIPMAILAQADDRESS_;
			iTEMBAGFULLMAILTITLE_ = other.iTEMBAGFULLMAILTITLE_;
			iTEMBAGFULLMAILCONTENT_ = other.iTEMBAGFULLMAILCONTENT_;
			dAILYCLEARHOUR_ = other.dAILYCLEARHOUR_;
			dAILYCLEARMIN_ = other.dAILYCLEARMIN_;
			wEEKCLEARDAY_ = other.wEEKCLEARDAY_;
			wEEKCLEARHOUR_ = other.wEEKCLEARHOUR_;
			wEEKCLEARMIN_ = other.wEEKCLEARMIN_;
			sECSCENEIDDanmaku_ = other.sECSCENEIDDanmaku_;
			sECSCENEIDPrivateChat_ = other.sECSCENEIDPrivateChat_;
			sECSCENEIDCreatName_ = other.sECSCENEIDCreatName_;
			sECSCENEIDRename_ = other.sECSCENEIDRename_;
			sECSCENEIDCreatTeamTips_ = other.sECSCENEIDCreatTeamTips_;
			sECSCENEIDRenameTeamTips_ = other.sECSCENEIDRenameTeamTips_;
			sECSCENEIDACTSendBless_ = other.sECSCENEIDACTSendBless_;
			bANLOGINMSG_ = other.bANLOGINMSG_;
			bANLOGINFOREVERMSG_ = other.bANLOGINFOREVERMSG_;
			bANCHANGEROLENAMEMSG_ = other.bANCHANGEROLENAMEMSG_;
			bANCHANGEROLENAMEFOREVER_ = other.bANCHANGEROLENAMEFOREVER_;
			mATCHARENASEARCHWINPERCENTCOUNT_ = other.mATCHARENASEARCHWINPERCENTCOUNT_;
			mATCHARENAMATCHCOUNTEVERYLOOP_ = other.mATCHARENAMATCHCOUNTEVERYLOOP_;
			mATCHINITMATCHSCORE_ = other.mATCHINITMATCHSCORE_;
			aCTREWARDMAILTEMPLATEID_ = other.aCTREWARDMAILTEMPLATEID_;
			dELAYSHOWSTREAMERSTATUSMIN_ = other.dELAYSHOWSTREAMERSTATUSMIN_;
			dELAYSHOWSTREAMERSTATUSMAX_ = other.dELAYSHOWSTREAMERSTATUSMAX_;
			vIDEODEFAULTSECRETKEY_ = other.vIDEODEFAULTSECRETKEY_;
			lADDERBEGINHOUR_ = other.lADDERBEGINHOUR_;
			lADDERENDHOUR_ = other.lADDERENDHOUR_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSvrConstant Clone()
		{
			return new CSvrConstant(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSvrConstant)(this)).Equals((CSvrConstant)(other as CSvrConstant));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSvrConstant other)
		{
			int num = ((other != null) ? 37 : 4);
			while (true)
			{
				switch (num)
				{
				case 53:
					return (byte)(0) != 0;
				case 27:
					return (byte)(0) != 0;
				case 44:
					num = ((((CSvrConstant)(this)).SECSCENEIDRenameTeamTips != ((CSvrConstant)(other)).SECSCENEIDRenameTeamTips) ? 48 : 11);
					break;
				case 3:
					num = ((((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMIN == ((CSvrConstant)(other)).DELAYSHOWSTREAMERSTATUSMIN) ? 1 : 14);
					break;
				case 31:
					return (byte)(0) != 0;
				case 22:
					num = ((!(((CSvrConstant)(this)).BANLOGINMSG != ((CSvrConstant)(other)).BANLOGINMSG)) ? 49 : 19);
					break;
				case 62:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 47:
					return (byte)(0) != 0;
				case 21:
					num = ((((CSvrConstant)(this)).SECSCENEIDCreatTeamTips == ((CSvrConstant)(other)).SECSCENEIDCreatTeamTips) ? 44 : 17);
					break;
				case 26:
					num = ((((CSvrConstant)(this)).MATCHARENASEARCHWINPERCENTCOUNT != ((CSvrConstant)(other)).MATCHARENASEARCHWINPERCENTCOUNT) ? 61 : 55);
					break;
				case 24:
					num = ((((CSvrConstant)(this)).WEEKCLEARHOUR != ((CSvrConstant)(other)).WEEKCLEARHOUR) ? 18 : 2);
					break;
				case 64:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = ((((CSvrConstant)(this)).WEEKCLEARDAY != ((CSvrConstant)(other)).WEEKCLEARDAY) ? 27 : 24);
					break;
				case 48:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 32:
					num = ((((CSvrConstant)(this)).SECSCENEIDRename == ((CSvrConstant)(other)).SECSCENEIDRename) ? 21 : 13);
					break;
				case 56:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 30:
					num = ((((CSvrConstant)(this)).BANCHANGEROLENAMEMSG != ((CSvrConstant)(other)).BANCHANGEROLENAMEMSG) ? 7 : 43);
					break;
				case 19:
					return (byte)(0) != 0;
				case 49:
					num = ((!(((CSvrConstant)(this)).BANLOGINFOREVERMSG != ((CSvrConstant)(other)).BANLOGINFOREVERMSG)) ? 30 : 53);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 54:
					num = ((!(((CSvrConstant)(this)).ITEMBAGFULLMAILCONTENT != ((CSvrConstant)(other)).ITEMBAGFULLMAILCONTENT)) ? 42 : 29);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 38:
					return (byte)(0) != 0;
				case 33:
					num = ((((CSvrConstant)(this)).ITEMBAGFULLMAILTITLE != ((CSvrConstant)(other)).ITEMBAGFULLMAILTITLE) ? 60 : 54);
					break;
				case 20:
					num = ((((CSvrConstant)(this)).LADDERENDHOUR != ((CSvrConstant)(other)).LADDERENDHOUR) ? 63 : 12);
					break;
				case 42:
					num = ((((CSvrConstant)(this)).DAILYCLEARHOUR != ((CSvrConstant)(other)).DAILYCLEARHOUR) ? 36 : 10);
					break;
				case 36:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 28:
					num = ((((CSvrConstant)(this)).SECSCENEIDCreatName != ((CSvrConstant)(other)).SECSCENEIDCreatName) ? 64 : 32);
					break;
				case 58:
					return (byte)(0) != 0;
				case 51:
					num = ((!(((CSvrConstant)(this)).VIDEODEFAULTSECRETKEY != ((CSvrConstant)(other)).VIDEODEFAULTSECRETKEY)) ? 40 : 5);
					break;
				case 46:
					num = ((((CSvrConstant)(this)).SECSCENEIDDanmaku == ((CSvrConstant)(other)).SECSCENEIDDanmaku) ? 52 : 15);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((CSvrConstant)(this)).DAILYCLEARMIN != ((CSvrConstant)(other)).DAILYCLEARMIN) ? 45 : 16);
					break;
				default:
					return (byte)(0) != 0;
				case 50:
					num = ((((CSvrConstant)(this)).IDIPMAILSENDER != ((CSvrConstant)(other)).IDIPMAILSENDER) ? 62 : 59);
					break;
				case 35:
					num = ((((CSvrConstant)(this)).MATCHINITMATCHSCORE != ((CSvrConstant)(other)).MATCHINITMATCHSCORE) ? 41 : 8);
					break;
				case 34:
					return (byte)(0) != 0;
				case 25:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 60:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 65:
					num = ((!(((CSvrConstant)(this)).IDIPMAILAQSENDER != ((CSvrConstant)(other)).IDIPMAILAQSENDER)) ? 57 : 47);
					break;
				case 29:
					return (byte)(0) != 0;
				case 59:
					num = ((!(((CSvrConstant)(this)).IDIPMAILADDRESS != ((CSvrConstant)(other)).IDIPMAILADDRESS)) ? 65 : 0);
					break;
				case 2:
					num = ((((CSvrConstant)(this)).WEEKCLEARMIN != ((CSvrConstant)(other)).WEEKCLEARMIN) ? 23 : 46);
					break;
				case 40:
					num = ((((CSvrConstant)(this)).LADDERBEGINHOUR != ((CSvrConstant)(other)).LADDERBEGINHOUR) ? 34 : 20);
					break;
				case 52:
					num = ((((CSvrConstant)(this)).SECSCENEIDPrivateChat == ((CSvrConstant)(other)).SECSCENEIDPrivateChat) ? 28 : 31);
					break;
				case 57:
					num = ((((CSvrConstant)(this)).IDIPMAILAQADDRESS != ((CSvrConstant)(other)).IDIPMAILAQADDRESS) ? 56 : 33);
					break;
				case 63:
					return (byte)(0) != 0;
				case 45:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 17:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMAX != ((CSvrConstant)(other)).DELAYSHOWSTREAMERSTATUSMAX) ? 25 : 51);
					break;
				case 61:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((CSvrConstant)(this)).SECSCENEIDACTSendBless == ((CSvrConstant)(other)).SECSCENEIDACTSendBless) ? 22 : 39);
					break;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 43:
					num = ((((CSvrConstant)(this)).BANCHANGEROLENAMEFOREVER != ((CSvrConstant)(other)).BANCHANGEROLENAMEFOREVER) ? 58 : 26);
					break;
				case 39:
					return (byte)(0) != 0;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 37:
					num = ((other != this) ? 50 : 9);
					break;
				case 55:
					num = ((((CSvrConstant)(this)).MATCHARENAMATCHCOUNTEVERYLOOP != ((CSvrConstant)(other)).MATCHARENAMATCHCOUNTEVERYLOOP) ? 38 : 35);
					break;
				case 8:
					num = ((((CSvrConstant)(this)).ACTREWARDMAILTEMPLATEID != ((CSvrConstant)(other)).ACTREWARDMAILTEMPLATEID) ? 6 : 3);
					break;
				case 41:
					return (byte)(0) != 0;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 41;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 60:
					if (((CSvrConstant)(this)).SECSCENEIDRenameTeamTips != 0)
					{
						num = 61;
						continue;
					}
					goto IL_090c;
				case 43:
					num2 ^= ((CSvrConstant)(this)).SECSCENEIDCreatName.GetHashCode();
					goto IL_094e;
				case 23:
					if (((CSvrConstant)(this)).SECSCENEIDDanmaku != 0)
					{
						num = 4;
						continue;
					}
					goto IL_087a;
				case 8:
					if (((CSvrConstant)(this)).IDIPMAILADDRESS.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_04d2;
				case 22:
					if (((CSvrConstant)(this)).BANLOGINFOREVERMSG.Length != 0)
					{
						num = 54;
						continue;
					}
					goto IL_057b;
				case 6:
					if (((CSvrConstant)(this)).BANCHANGEROLENAMEFOREVER.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_07ac;
				case 51:
					if (((CSvrConstant)(this)).VIDEODEFAULTSECRETKEY.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0287;
				case 14:
					num2 = ExprUtility.Xor((num2), (((CSvrConstant)(this)).IDIPMAILADDRESS.GetHashCode()));
					goto IL_04d2;
				case 19:
					num2 = ExprUtility.Xor((num2), (((CSvrConstant)(this)).ITEMBAGFULLMAILTITLE.GetHashCode()));
					goto IL_04dd;
				case 55:
					if (((CSvrConstant)(this)).SECSCENEIDPrivateChat != 0)
					{
						num = 56;
						continue;
					}
					goto IL_081a;
				case 58:
					num2 ^= ((CSvrConstant)(this)).WEEKCLEARMIN.GetHashCode();
					goto IL_04c7;
				case 52:
					if (((CSvrConstant)(this)).LADDERBEGINHOUR != 0)
					{
						num = 36;
						continue;
					}
					goto IL_0591;
				case 0:
					if (((CSvrConstant)(this)).WEEKCLEARDAY != 0)
					{
						num = 63;
						continue;
					}
					goto IL_064c;
				case 25:
					if (((CSvrConstant)(this)).WEEKCLEARMIN != 0)
					{
						num = 58;
						continue;
					}
					goto IL_04c7;
				default:
					num2 = 1;
					if (((CSvrConstant)(this)).IDIPMAILSENDER.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_09a1;
				case 30:
					if (((CSvrConstant)(this)).MATCHINITMATCHSCORE != 0)
					{
						num = 53;
						continue;
					}
					goto IL_0917;
				case 13:
					num2 = ExprUtility.Xor((num2), (((CSvrConstant)(this)).SECSCENEIDACTSendBless.GetHashCode()));
					goto IL_092d;
				case 12:
					if (((CSvrConstant)(this)).IDIPMAILAQADDRESS.Length != 0)
					{
						num = 38;
						continue;
					}
					goto IL_055b;
				case 49:
					num2 ^= ((CSvrConstant)(this)).MATCHARENAMATCHCOUNTEVERYLOOP.GetHashCode();
					goto IL_0938;
				case 11:
					num2 = ExprUtility.Xor((num2), (((CSvrConstant)(this)).MATCHARENASEARCHWINPERCENTCOUNT.GetHashCode()));
					goto IL_089a;
				case 16:
					num2 ^= ((CSvrConstant)(this)).DAILYCLEARHOUR.GetHashCode();
					goto IL_0384;
				case 35:
					if (((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMIN != 0)
					{
						num = 26;
						continue;
					}
					goto IL_066d;
				case 20:
					if (((CSvrConstant)(this)).ITEMBAGFULLMAILCONTENT.Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0678;
				case 29:
					num2 ^= ((CSvrConstant)(this)).SECSCENEIDCreatTeamTips.GetHashCode();
					goto IL_01ea;
				case 54:
					num2 ^= ((CSvrConstant)(this)).BANLOGINFOREVERMSG.GetHashCode();
					goto IL_057b;
				case 57:
					if (((CSvrConstant)(this)).MATCHARENAMATCHCOUNTEVERYLOOP != 0)
					{
						num = 49;
						continue;
					}
					goto IL_0938;
				case 21:
					num2 ^= ((CSvrConstant)(this)).BANCHANGEROLENAMEMSG.GetHashCode();
					goto IL_0477;
				case 15:
					num2 ^= ((CSvrConstant)(this)).WEEKCLEARHOUR.GetHashCode();
					goto IL_0292;
				case 39:
					if (((CSvrConstant)(this)).LADDERENDHOUR != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0620;
				case 28:
					if (((CSvrConstant)(this)).SECSCENEIDCreatName != 0)
					{
						num = 43;
						continue;
					}
					goto IL_094e;
				case 45:
					num2 ^= ((CSvrConstant)(this)).BANLOGINMSG.GetHashCode();
					goto IL_043e;
				case 44:
					if (_unknownFields != null)
					{
						num = 31;
						continue;
					}
					break;
				case 38:
					num2 ^= ((CSvrConstant)(this)).IDIPMAILAQADDRESS.GetHashCode();
					goto IL_055b;
				case 18:
					num2 ^= ((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMAX.GetHashCode();
					goto IL_0943;
				case 61:
					num2 ^= ((CSvrConstant)(this)).SECSCENEIDRenameTeamTips.GetHashCode();
					goto IL_090c;
				case 40:
					num2 ^= ((CSvrConstant)(this)).IDIPMAILAQSENDER.GetHashCode();
					goto IL_0461;
				case 50:
					if (((CSvrConstant)(this)).DAILYCLEARMIN != 0)
					{
						num = 59;
						continue;
					}
					goto IL_038f;
				case 3:
					num2 = ExprUtility.Xor((num2), (((CSvrConstant)(this)).LADDERENDHOUR.GetHashCode()));
					goto IL_0620;
				case 63:
					num2 ^= ((CSvrConstant)(this)).WEEKCLEARDAY.GetHashCode();
					goto IL_064c;
				case 26:
					num2 = ExprUtility.Xor((num2), (((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMIN.GetHashCode()));
					goto IL_066d;
				case 2:
					num2 ^= ((CSvrConstant)(this)).BANCHANGEROLENAMEFOREVER.GetHashCode();
					goto IL_07ac;
				case 47:
					if (((CSvrConstant)(this)).SECSCENEIDRename != 0)
					{
						num = 46;
						continue;
					}
					goto IL_01df;
				case 1:
					if (((CSvrConstant)(this)).BANLOGINMSG.Length != 0)
					{
						num = 45;
						continue;
					}
					goto IL_043e;
				case 62:
					if (((CSvrConstant)(this)).IDIPMAILAQSENDER.Length != 0)
					{
						num = 40;
						continue;
					}
					goto IL_0461;
				case 56:
					num2 ^= ((CSvrConstant)(this)).SECSCENEIDPrivateChat.GetHashCode();
					goto IL_081a;
				case 27:
					if (((CSvrConstant)(this)).SECSCENEIDACTSendBless != 0)
					{
						num = 13;
						continue;
					}
					goto IL_092d;
				case 17:
					num2 = ExprUtility.Xor((num2), (((CSvrConstant)(this)).IDIPMAILSENDER.GetHashCode()));
					goto IL_09a1;
				case 9:
					if (((CSvrConstant)(this)).SECSCENEIDCreatTeamTips != 0)
					{
						num = 29;
						continue;
					}
					goto IL_01ea;
				case 32:
					if (((CSvrConstant)(this)).WEEKCLEARHOUR != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0292;
				case 34:
					if (((CSvrConstant)(this)).BANCHANGEROLENAMEMSG.Length != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0477;
				case 5:
					num2 ^= ((CSvrConstant)(this)).VIDEODEFAULTSECRETKEY.GetHashCode();
					goto IL_0287;
				case 31:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 46:
					num2 ^= ((CSvrConstant)(this)).SECSCENEIDRename.GetHashCode();
					goto IL_01df;
				case 59:
					num2 = ExprUtility.Xor((num2), (((CSvrConstant)(this)).DAILYCLEARMIN.GetHashCode()));
					goto IL_038f;
				case 42:
					if (((CSvrConstant)(this)).ACTREWARDMAILTEMPLATEID != 0)
					{
						num = 48;
						continue;
					}
					goto IL_098b;
				case 7:
					if (((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMAX != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0943;
				case 53:
					num2 ^= ((CSvrConstant)(this)).MATCHINITMATCHSCORE.GetHashCode();
					goto IL_0917;
				case 37:
					if (((CSvrConstant)(this)).MATCHARENASEARCHWINPERCENTCOUNT != 0)
					{
						num = 11;
						continue;
					}
					goto IL_089a;
				case 10:
					if (((CSvrConstant)(this)).DAILYCLEARHOUR != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0384;
				case 48:
					num2 ^= ((CSvrConstant)(this)).ACTREWARDMAILTEMPLATEID.GetHashCode();
					goto IL_098b;
				case 33:
					if (((CSvrConstant)(this)).ITEMBAGFULLMAILTITLE.Length != 0)
					{
						num = 19;
						continue;
					}
					goto IL_04dd;
				case 4:
					num2 ^= ((CSvrConstant)(this)).SECSCENEIDDanmaku.GetHashCode();
					goto IL_087a;
				case 24:
					num2 ^= ((CSvrConstant)(this)).ITEMBAGFULLMAILCONTENT.GetHashCode();
					goto IL_0678;
				case 36:
					{
						num2 ^= ((CSvrConstant)(this)).LADDERBEGINHOUR.GetHashCode();
						goto IL_0591;
					}
					IL_064c:
					num = 32;
					continue;
					IL_0591:
					num = 39;
					continue;
					IL_098b:
					num = 35;
					continue;
					IL_04c7:
					num = 23;
					continue;
					IL_090c:
					num = 27;
					continue;
					IL_081a:
					num = 28;
					continue;
					IL_04dd:
					num = 20;
					continue;
					IL_01df:
					num = 9;
					continue;
					IL_038f:
					num = 0;
					continue;
					IL_0461:
					num = 12;
					continue;
					IL_0943:
					num = 51;
					continue;
					IL_087a:
					num = 55;
					continue;
					IL_043e:
					num = 22;
					continue;
					IL_0287:
					num = 52;
					continue;
					IL_0620:
					num = 44;
					continue;
					IL_0292:
					num = 25;
					continue;
					IL_0477:
					num = 6;
					continue;
					IL_01ea:
					num = 60;
					continue;
					IL_07ac:
					num = 37;
					continue;
					IL_0678:
					num = 10;
					continue;
					IL_066d:
					num = 7;
					continue;
					IL_0384:
					num = 50;
					continue;
					IL_089a:
					num = 57;
					continue;
					IL_0938:
					num = 30;
					continue;
					IL_094e:
					num = 47;
					continue;
					IL_055b:
					num = 33;
					continue;
					IL_092d:
					num = 1;
					continue;
					IL_057b:
					num = 34;
					continue;
					IL_0917:
					num = 42;
					continue;
					IL_09a1:
					num = 8;
					continue;
					IL_04d2:
					num = 62;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_1056_default;
			__obf_state_1056_22:
				if (((CSvrConstant)(this)).BANCHANGEROLENAMEFOREVER.Length != 0)
				{
					goto __obf_state_1056_2;
				}
				goto IL_040f;
			__obf_state_1056_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1057169443), (1866974592)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).SECSCENEIDCreatTeamTips));
				goto IL_047b;
			__obf_state_1056_39:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1155293315), (-1155293091)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMAX));
				goto IL_0c54;
			__obf_state_1056_47:
				if (((CSvrConstant)(this)).MATCHARENASEARCHWINPERCENTCOUNT != 0)
				{
					goto __obf_state_1056_12;
				}
				goto IL_0ccb;
			__obf_state_1056_38:
				if (((CSvrConstant)(this)).ACTREWARDMAILTEMPLATEID != 0)
				{
					goto __obf_state_1056_61;
				}
				goto IL_091b;
			__obf_state_1056_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).BANCHANGEROLENAMEFOREVER));
				goto IL_040f;
			__obf_state_1056_23:
				if (((CSvrConstant)(this)).SECSCENEIDDanmaku != 0)
				{
					goto __obf_state_1056_30;
				}
				goto IL_0669;
			__obf_state_1056_21:
				if (((CSvrConstant)(this)).IDIPMAILADDRESS.Length != 0)
				{
					goto __obf_state_1056_29;
				}
				goto IL_0883;
			__obf_state_1056_34:
				if (((CSvrConstant)(this)).ITEMBAGFULLMAILCONTENT.Length != 0)
				{
					goto __obf_state_1056_45;
				}
				goto IL_0cb5;
			__obf_state_1056_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(144))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).SECSCENEIDACTSendBless));
				goto IL_0c5f;
			__obf_state_1056_50:
				if (((CSvrConstant)(this)).SECSCENEIDPrivateChat != 0)
				{
					goto __obf_state_1056_7;
				}
				goto IL_0c21;
			__obf_state_1056_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(200))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).MATCHINITMATCHSCORE));
				goto IL_0333;
			__obf_state_1056_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).SECSCENEIDDanmaku));
				goto IL_0669;
			__obf_state_1056_61:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(208))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).ACTREWARDMAILTEMPLATEID));
				goto IL_091b;
			__obf_state_1056_63:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).SECSCENEIDRenameTeamTips));
				goto IL_0328;
			__obf_state_1056_28:
				if (_unknownFields != null)
				{
					goto __obf_state_1056_54;
				}
				return;
			__obf_state_1056_25:
				if (((CSvrConstant)(this)).DAILYCLEARHOUR != 0)
				{
					goto __obf_state_1056_11;
				}
				goto IL_025b;
			__obf_state_1056_17:
				if (((CSvrConstant)(this)).VIDEODEFAULTSECRETKEY.Length != 0)
				{
					goto __obf_state_1056_46;
				}
				goto IL_09d5;
			__obf_state_1056_53:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).SECSCENEIDCreatName));
				goto IL_0a8c;
			__obf_state_1056_44:
				if (((CSvrConstant)(this)).WEEKCLEARHOUR != 0)
				{
					goto __obf_state_1056_58;
				}
				goto IL_09ca;
			__obf_state_1056_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)184)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).MATCHARENASEARCHWINPERCENTCOUNT));
				goto IL_0ccb;
			__obf_state_1056_56:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((429175163), (-429174915)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).LADDERENDHOUR));
				goto IL_0353;
			__obf_state_1056_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).ITEMBAGFULLMAILTITLE));
				goto IL_06e7;
			__obf_state_1056_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).DAILYCLEARHOUR));
				goto IL_025b;
			__obf_state_1056_35:
				if (((CSvrConstant)(this)).BANLOGINMSG.Length != 0)
				{
					goto __obf_state_1056_13;
				}
				goto IL_06aa;
			__obf_state_1056_4:
				if (((CSvrConstant)(this)).MATCHARENAMATCHCOUNTEVERYLOOP != 0)
				{
					goto __obf_state_1056_40;
				}
				goto IL_0d3a;
			__obf_state_1056_20:
				if (((CSvrConstant)(this)).LADDERBEGINHOUR != 0)
				{
					goto __obf_state_1056_43;
				}
				goto IL_0c8a;
			__obf_state_1056_33:
				if (((CSvrConstant)(this)).SECSCENEIDRename != 0)
				{
					goto __obf_state_1056_49;
				}
				goto IL_0c6a;
			__obf_state_1056_52:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).IDIPMAILAQADDRESS));
				goto IL_0bac;
			__obf_state_1056_41:
				if (((CSvrConstant)(this)).SECSCENEIDACTSendBless != 0)
				{
					goto __obf_state_1056_31;
				}
				goto IL_0c5f;
			__obf_state_1056_60:
				if (((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMIN != 0)
				{
					goto __obf_state_1056_1;
				}
				goto IL_06b5;
			__obf_state_1056_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).BANCHANGEROLENAMEMSG));
				goto IL_0910;
			__obf_state_1056_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).WEEKCLEARDAY));
				goto IL_0271;
			__obf_state_1056_40:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)192)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).MATCHARENAMATCHCOUNTEVERYLOOP));
				goto IL_0d3a;
			__obf_state_1056_59:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).DAILYCLEARMIN));
				goto IL_063e;
			__obf_state_1056_54:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1056_18:
				if (((CSvrConstant)(this)).IDIPMAILAQSENDER.Length != 0)
				{
					goto __obf_state_1056_19;
				}
				goto IL_0731;
			__obf_state_1056_62:
				if (((CSvrConstant)(this)).WEEKCLEARMIN != 0)
				{
					goto __obf_state_1056_3;
				}
				goto IL_05f6;
			__obf_state_1056_55:
				if (((CSvrConstant)(this)).SECSCENEIDRenameTeamTips != 0)
				{
					goto __obf_state_1056_63;
				}
				goto IL_0328;
			__obf_state_1056_49:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-171522565), (171522685)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).SECSCENEIDRename));
				goto IL_0c6a;
			__obf_state_1056_42:
				if (((CSvrConstant)(this)).BANLOGINFOREVERMSG.Length != 0)
				{
					goto __obf_state_1056_27;
				}
				goto IL_03c8;
			__obf_state_1056_36:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).IDIPMAILSENDER));
				goto IL_0c16;
			__obf_state_1056_57:
				if (((CSvrConstant)(this)).SECSCENEIDCreatTeamTips != 0)
				{
					goto __obf_state_1056_32;
				}
				goto IL_047b;
			__obf_state_1056_51:
				if (((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMAX != 0)
				{
					goto __obf_state_1056_39;
				}
				goto IL_0c54;
			__obf_state_1056_43:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)240)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).LADDERBEGINHOUR));
				goto IL_0c8a;
			__obf_state_1056_37:
				if (((CSvrConstant)(this)).BANCHANGEROLENAMEMSG.Length != 0)
				{
					goto __obf_state_1056_16;
				}
				goto IL_0910;
			__obf_state_1056_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).BANLOGINMSG));
				goto IL_06aa;
			__obf_state_1056_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).IDIPMAILAQSENDER));
				goto IL_0731;
			__obf_state_1056_10:
				if (((CSvrConstant)(this)).WEEKCLEARDAY != 0)
				{
					goto __obf_state_1056_6;
				}
				goto IL_0271;
			__obf_state_1056_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(216))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMIN));
				goto IL_06b5;
			__obf_state_1056_48:
				if (((CSvrConstant)(this)).SECSCENEIDCreatName != 0)
				{
					goto __obf_state_1056_53;
				}
				goto IL_0a8c;
			__obf_state_1056_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).IDIPMAILADDRESS));
				goto IL_0883;
			__obf_state_1056_default:
				if (((CSvrConstant)(this)).IDIPMAILSENDER.Length != 0)
				{
					goto __obf_state_1056_36;
				}
				goto IL_0c16;
			__obf_state_1056_26:
				if (((CSvrConstant)(this)).IDIPMAILAQADDRESS.Length != 0)
				{
					goto __obf_state_1056_52;
				}
				goto IL_0bac;
			__obf_state_1056_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).WEEKCLEARMIN));
				goto IL_05f6;
			__obf_state_1056_45:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).ITEMBAGFULLMAILCONTENT));
				goto IL_0cb5;
			__obf_state_1056_8:
				if (((CSvrConstant)(this)).LADDERENDHOUR != 0)
				{
					goto __obf_state_1056_56;
				}
				goto IL_0353;
			__obf_state_1056_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).BANLOGINFOREVERMSG));
				goto IL_03c8;
			__obf_state_1056_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).SECSCENEIDPrivateChat));
				goto IL_0c21;
			__obf_state_1056_0:
				if (((CSvrConstant)(this)).DAILYCLEARMIN != 0)
				{
					goto __obf_state_1056_59;
				}
				goto IL_063e;
			__obf_state_1056_5:
				if (((CSvrConstant)(this)).MATCHINITMATCHSCORE != 0)
				{
					goto __obf_state_1056_14;
				}
				goto IL_0333;
			__obf_state_1056_9:
				if (((CSvrConstant)(this)).ITEMBAGFULLMAILTITLE.Length != 0)
				{
					goto __obf_state_1056_15;
				}
				goto IL_06e7;
			__obf_state_1056_46:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrConstant)(this)).VIDEODEFAULTSECRETKEY));
				goto IL_09d5;
			__obf_state_1056_58:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrConstant)(this)).WEEKCLEARHOUR));
					goto IL_09ca;
				}
			IL_0333:
				goto __obf_state_1056_38;
			IL_0c21:
				goto __obf_state_1056_48;
			IL_0c5f:
				goto __obf_state_1056_35;
			IL_0c54:
				goto __obf_state_1056_17;
			IL_0c16:
				goto __obf_state_1056_21;
			IL_0cb5:
				goto __obf_state_1056_25;
			IL_03c8:
				goto __obf_state_1056_37;
			IL_05f6:
				goto __obf_state_1056_23;
			IL_0883:
				goto __obf_state_1056_18;
			IL_0731:
				goto __obf_state_1056_26;
			IL_063e:
				goto __obf_state_1056_10;
			IL_0271:
				goto __obf_state_1056_44;
			IL_0910:
				goto __obf_state_1056_22;
			IL_06b5:
				goto __obf_state_1056_51;
			IL_047b:
				goto __obf_state_1056_55;
			IL_0bac:
				goto __obf_state_1056_9;
			IL_0669:
				goto __obf_state_1056_50;
			IL_0c6a:
				goto __obf_state_1056_57;
			IL_0c8a:
				goto __obf_state_1056_8;
			IL_0d3a:
				goto __obf_state_1056_5;
			IL_06aa:
				goto __obf_state_1056_42;
			IL_06e7:
				goto __obf_state_1056_34;
			IL_0353:
				goto __obf_state_1056_28;
			IL_091b:
				goto __obf_state_1056_60;
			IL_09ca:
				goto __obf_state_1056_62;
			IL_0a8c:
				goto __obf_state_1056_33;
			IL_09d5:
				goto __obf_state_1056_20;
			IL_040f:
				goto __obf_state_1056_47;
			IL_025b:
				goto __obf_state_1056_0;
			IL_0ccb:
				goto __obf_state_1056_4;
			IL_0328:
				goto __obf_state_1056_41;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 47;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).WEEKCLEARDAY));
					goto IL_05eb;
				case 2:
					if (((CSvrConstant)(this)).MATCHARENASEARCHWINPERCENTCOUNT != 0)
					{
						num = 53;
						continue;
					}
					goto IL_05f6;
				case 7:
					if (((CSvrConstant)(this)).SECSCENEIDDanmaku != 0)
					{
						num = 29;
						continue;
					}
					goto IL_0601;
				case 33:
					if (((CSvrConstant)(this)).BANCHANGEROLENAMEMSG.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0770;
				case 27:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).IDIPMAILSENDER));
					goto IL_0214;
				case 46:
					if (((CSvrConstant)(this)).BANCHANGEROLENAMEFOREVER.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0158;
				case 53:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).MATCHARENASEARCHWINPERCENTCOUNT))));
					goto IL_05f6;
				case 30:
					if (((CSvrConstant)(this)).ITEMBAGFULLMAILCONTENT.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0364;
				case 17:
					if (_unknownFields != null)
					{
						num = 51;
						continue;
					}
					break;
				case 63:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).DAILYCLEARHOUR));
					goto IL_068b;
				case 31:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).ACTREWARDMAILTEMPLATEID))))));
					goto IL_0a42;
				case 18:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).ITEMBAGFULLMAILCONTENT));
					goto IL_0364;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).SECSCENEIDCreatName));
					goto IL_01ce;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).IDIPMAILAQADDRESS));
					goto IL_0559;
				case 25:
					if (((CSvrConstant)(this)).SECSCENEIDCreatTeamTips != 0)
					{
						num = 49;
						continue;
					}
					goto IL_046b;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).IDIPMAILAQSENDER));
					goto IL_0265;
				case 44:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).ITEMBAGFULLMAILTITLE))));
					goto IL_01e4;
				case 16:
					if (((CSvrConstant)(this)).DAILYCLEARMIN != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0aad;
				case 28:
					if (((CSvrConstant)(this)).IDIPMAILAQSENDER.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0265;
				case 48:
					if (((CSvrConstant)(this)).WEEKCLEARDAY != 0)
					{
						num = 19;
						continue;
					}
					goto IL_05eb;
				case 1:
					if (((CSvrConstant)(this)).ITEMBAGFULLMAILTITLE.Length != 0)
					{
						num = 44;
						continue;
					}
					goto IL_01e4;
				case 41:
					if (((CSvrConstant)(this)).MATCHARENAMATCHCOUNTEVERYLOOP != 0)
					{
						num = 22;
						continue;
					}
					goto IL_05e0;
				case 22:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).MATCHARENAMATCHCOUNTEVERYLOOP))));
					goto IL_05e0;
				case 20:
					if (((CSvrConstant)(this)).BANLOGINFOREVERMSG.Length != 0)
					{
						num = 45;
						continue;
					}
					goto IL_07a9;
				case 51:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 39:
					if (((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMIN != 0)
					{
						num = 43;
						continue;
					}
					goto IL_034e;
				case 21:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).SECSCENEIDPrivateChat))));
					goto IL_0539;
				case 14:
					if (((CSvrConstant)(this)).SECSCENEIDRename != 0)
					{
						num = 35;
						continue;
					}
					goto IL_07fd;
				case 35:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).SECSCENEIDRename));
					goto IL_07fd;
				case 29:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).SECSCENEIDDanmaku));
					goto IL_0601;
				case 50:
					if (((CSvrConstant)(this)).SECSCENEIDACTSendBless != 0)
					{
						num = 59;
						continue;
					}
					goto IL_0359;
				case 0:
					if (((CSvrConstant)(this)).DAILYCLEARHOUR != 0)
					{
						num = 63;
						continue;
					}
					goto IL_068b;
				case 52:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMAX));
					goto IL_04fc;
				case 58:
					if (((CSvrConstant)(this)).WEEKCLEARHOUR != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0765;
				case 45:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).BANLOGINFOREVERMSG));
					goto IL_07a9;
				case 24:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).BANLOGINMSG))))));
					goto IL_0744;
				case 62:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).SECSCENEIDRenameTeamTips));
					goto IL_0bb4;
				case 8:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).BANCHANGEROLENAMEFOREVER))));
					goto IL_0158;
				case 38:
					if (((CSvrConstant)(this)).ACTREWARDMAILTEMPLATEID != 0)
					{
						num = 31;
						continue;
					}
					goto IL_0a42;
				case 55:
					if (((CSvrConstant)(this)).WEEKCLEARMIN != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0adb;
				case 60:
					if (((CSvrConstant)(this)).SECSCENEIDCreatName != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01ce;
				case 43:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMIN));
					goto IL_034e;
				case 57:
					if (((CSvrConstant)(this)).IDIPMAILAQADDRESS.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0559;
				case 13:
					if (((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMAX != 0)
					{
						num = 52;
						continue;
					}
					goto IL_04fc;
				case 34:
					if (((CSvrConstant)(this)).LADDERBEGINHOUR != 0)
					{
						num = 54;
						continue;
					}
					goto IL_0429;
				case 4:
					if (((CSvrConstant)(this)).LADDERENDHOUR != 0)
					{
						num = 56;
						continue;
					}
					goto IL_0739;
				case 26:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).IDIPMAILADDRESS))));
					goto IL_0b7e;
				case 42:
					if (((CSvrConstant)(this)).BANLOGINMSG.Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0744;
				case 36:
					if (((CSvrConstant)(this)).MATCHINITMATCHSCORE != 0)
					{
						num = 61;
						continue;
					}
					goto IL_04c5;
				default:
					num2 = 0;
					if (((CSvrConstant)(this)).IDIPMAILSENDER.Length != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0214;
				case 37:
					if (((CSvrConstant)(this)).SECSCENEIDRenameTeamTips != 0)
					{
						num = 62;
						continue;
					}
					goto IL_0bb4;
				case 61:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).MATCHINITMATCHSCORE))));
					goto IL_04c5;
				case 10:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).VIDEODEFAULTSECRETKEY))));
					goto IL_0869;
				case 59:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).SECSCENEIDACTSendBless));
					goto IL_0359;
				case 32:
					if (((CSvrConstant)(this)).VIDEODEFAULTSECRETKEY.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0869;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).WEEKCLEARHOUR));
					goto IL_0765;
				case 54:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).LADDERBEGINHOUR));
					goto IL_0429;
				case 11:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((CSvrConstant)(this)).BANCHANGEROLENAMEMSG));
					goto IL_0770;
				case 49:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).SECSCENEIDCreatTeamTips));
					goto IL_046b;
				case 23:
					if (((CSvrConstant)(this)).IDIPMAILADDRESS.Length != 0)
					{
						num = 26;
						continue;
					}
					goto IL_0b7e;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).DAILYCLEARMIN))));
					goto IL_0aad;
				case 56:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).LADDERENDHOUR))));
					goto IL_0739;
				case 40:
					if (((CSvrConstant)(this)).SECSCENEIDPrivateChat != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0539;
				case 9:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CSvrConstant)(this)).WEEKCLEARMIN))));
						goto IL_0adb;
					}
					IL_046b:
					num = 37;
					continue;
					IL_0559:
					num = 1;
					continue;
					IL_0869:
					num = 34;
					continue;
					IL_01ce:
					num = 14;
					continue;
					IL_04c5:
					num = 38;
					continue;
					IL_0b7e:
					num = 28;
					continue;
					IL_0a42:
					num = 39;
					continue;
					IL_0739:
					num = 17;
					continue;
					IL_0429:
					num = 4;
					continue;
					IL_068b:
					num = 16;
					continue;
					IL_0601:
					num = 40;
					continue;
					IL_0adb:
					num = 7;
					continue;
					IL_0bb4:
					num = 50;
					continue;
					IL_0744:
					num = 20;
					continue;
					IL_0364:
					num = 0;
					continue;
					IL_0765:
					num = 55;
					continue;
					IL_04fc:
					num = 32;
					continue;
					IL_0359:
					num = 42;
					continue;
					IL_05eb:
					num = 58;
					continue;
					IL_07fd:
					num = 25;
					continue;
					IL_0539:
					num = 60;
					continue;
					IL_0158:
					num = 2;
					continue;
					IL_034e:
					num = 13;
					continue;
					IL_07a9:
					num = 33;
					continue;
					IL_0214:
					num = 23;
					continue;
					IL_05e0:
					num = 36;
					continue;
					IL_05f6:
					num = 41;
					continue;
					IL_0770:
					num = 46;
					continue;
					IL_0aad:
					num = 48;
					continue;
					IL_01e4:
					num = 30;
					continue;
					IL_0265:
					num = 57;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSvrConstant other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1057_default;
			__obf_state_1057_30:
				((CSvrConstant)(this)).BANLOGINFOREVERMSG = (string)(((CSvrConstant)(other)).BANLOGINFOREVERMSG);
				goto IL_02f4;
			__obf_state_1057_8:
				if (((CSvrConstant)(other)).LADDERBEGINHOUR != 0)
				{
					goto __obf_state_1057_14;
				}
				goto IL_0715;
			__obf_state_1057_46:
				if (((CSvrConstant)(other)).LADDERENDHOUR != 0)
				{
					goto __obf_state_1057_13;
				}
				goto IL_06a9;
			__obf_state_1057_18:
				((CSvrConstant)(this)).SECSCENEIDRenameTeamTips = (((CSvrConstant)(other)).SECSCENEIDRenameTeamTips);
				goto IL_02ff;
			__obf_state_1057_51:
				if (((CSvrConstant)(other)).MATCHINITMATCHSCORE != 0)
				{
					goto __obf_state_1057_54;
				}
				goto IL_098a;
			__obf_state_1057_44:
				((CSvrConstant)(this)).SECSCENEIDDanmaku = (((CSvrConstant)(other)).SECSCENEIDDanmaku);
				goto IL_0204;
			__obf_state_1057_5:
				((CSvrConstant)(this)).ACTREWARDMAILTEMPLATEID = (((CSvrConstant)(other)).ACTREWARDMAILTEMPLATEID);
				goto IL_04ff;
			__obf_state_1057_3:
				((CSvrConstant)(this)).SECSCENEIDCreatName = (((CSvrConstant)(other)).SECSCENEIDCreatName);
				goto IL_069e;
			__obf_state_1057_62:
				if (((CSvrConstant)(other)).IDIPMAILAQADDRESS.Length != 0)
				{
					goto __obf_state_1057_24;
				}
				goto IL_0515;
			__obf_state_1057_35:
				((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMIN = (((CSvrConstant)(other)).DELAYSHOWSTREAMERSTATUSMIN);
				goto IL_0520;
			__obf_state_1057_53:
				((CSvrConstant)(this)).SECSCENEIDCreatTeamTips = (((CSvrConstant)(other)).SECSCENEIDCreatTeamTips);
				goto IL_028b;
			__obf_state_1057_4:
				if (((CSvrConstant)(other)).ACTREWARDMAILTEMPLATEID != 0)
				{
					goto __obf_state_1057_5;
				}
				goto IL_04ff;
			__obf_state_1057_42:
				((CSvrConstant)(this)).MATCHARENAMATCHCOUNTEVERYLOOP = (((CSvrConstant)(other)).MATCHARENAMATCHCOUNTEVERYLOOP);
				goto IL_08fb;
			__obf_state_1057_7:
				if (((CSvrConstant)(other)).WEEKCLEARMIN != 0)
				{
					goto __obf_state_1057_23;
				}
				goto IL_050a;
			__obf_state_1057_61:
				if (((CSvrConstant)(other)).IDIPMAILADDRESS.Length != 0)
				{
					goto __obf_state_1057_36;
				}
				goto IL_05ff;
			__obf_state_1057_52:
				((CSvrConstant)(this)).WEEKCLEARHOUR = (((CSvrConstant)(other)).WEEKCLEARHOUR);
				goto IL_020f;
			__obf_state_1057_54:
				((CSvrConstant)(this)).MATCHINITMATCHSCORE = (((CSvrConstant)(other)).MATCHINITMATCHSCORE);
				goto IL_098a;
			__obf_state_1057_22:
				((CSvrConstant)(this)).IDIPMAILSENDER = (string)(((CSvrConstant)(other)).IDIPMAILSENDER);
				goto IL_021a;
			__obf_state_1057_27:
				if (((CSvrConstant)(other)).MATCHARENAMATCHCOUNTEVERYLOOP != 0)
				{
					goto __obf_state_1057_42;
				}
				goto IL_08fb;
			__obf_state_1057_56:
				if (((CSvrConstant)(other)).IDIPMAILAQSENDER.Length != 0)
				{
					goto __obf_state_1057_0;
				}
				goto IL_01de;
			__obf_state_1057_59:
				if (((CSvrConstant)(other)).SECSCENEIDDanmaku != 0)
				{
					goto __obf_state_1057_44;
				}
				goto IL_0204;
			__obf_state_1057_32:
				((CSvrConstant)(this)).BANLOGINMSG = (string)(((CSvrConstant)(other)).BANLOGINMSG);
				goto IL_04de;
			__obf_state_1057_49:
				if (((CSvrConstant)(other)).SECSCENEIDACTSendBless != 0)
				{
					goto __obf_state_1057_31;
				}
				goto IL_0190;
			__obf_state_1057_57:
				if (((CSvrConstant)(other)).DELAYSHOWSTREAMERSTATUSMAX != 0)
				{
					goto __obf_state_1057_55;
				}
				goto IL_05b6;
			__obf_state_1057_6:
				if (((CSvrConstant)(other)).BANLOGINFOREVERMSG.Length != 0)
				{
					goto __obf_state_1057_30;
				}
				goto IL_02f4;
			__obf_state_1057_16:
				((CSvrConstant)(this)).SECSCENEIDPrivateChat = (((CSvrConstant)(other)).SECSCENEIDPrivateChat);
				goto IL_019b;
			__obf_state_1057_47:
				if (((CSvrConstant)(other)).WEEKCLEARDAY != 0)
				{
					goto __obf_state_1057_39;
				}
				goto IL_03e4;
			__obf_state_1057_default:
				if (((CSvrConstant)(other)).IDIPMAILSENDER.Length != 0)
				{
					goto __obf_state_1057_22;
				}
				goto IL_021a;
			__obf_state_1057_13:
				((CSvrConstant)(this)).LADDERENDHOUR = (((CSvrConstant)(other)).LADDERENDHOUR);
				goto IL_06a9;
			__obf_state_1057_10:
				if (((CSvrConstant)(other)).ITEMBAGFULLMAILTITLE.Length != 0)
				{
					goto __obf_state_1057_19;
				}
				goto IL_0640;
			__obf_state_1057_48:
				((CSvrConstant)(this)).MATCHARENASEARCHWINPERCENTCOUNT = (((CSvrConstant)(other)).MATCHARENASEARCHWINPERCENTCOUNT);
				goto IL_0456;
			__obf_state_1057_58:
				((CSvrConstant)(this)).SECSCENEIDRename = (((CSvrConstant)(other)).SECSCENEIDRename);
				goto IL_0876;
			__obf_state_1057_36:
				((CSvrConstant)(this)).IDIPMAILADDRESS = (string)(((CSvrConstant)(other)).IDIPMAILADDRESS);
				goto IL_05ff;
			__obf_state_1057_37:
				((CSvrConstant)(this)).DAILYCLEARHOUR = (((CSvrConstant)(other)).DAILYCLEARHOUR);
				goto IL_0800;
			__obf_state_1057_38:
				((CSvrConstant)(this)).BANCHANGEROLENAMEMSG = (string)(((CSvrConstant)(other)).BANCHANGEROLENAMEMSG);
				goto IL_06cf;
			__obf_state_1057_19:
				((CSvrConstant)(this)).ITEMBAGFULLMAILTITLE = (string)(((CSvrConstant)(other)).ITEMBAGFULLMAILTITLE);
				goto IL_0640;
			__obf_state_1057_14:
				((CSvrConstant)(this)).LADDERBEGINHOUR = (((CSvrConstant)(other)).LADDERBEGINHOUR);
				goto IL_0715;
			__obf_state_1057_41:
				if (((CSvrConstant)(other)).SECSCENEIDCreatTeamTips != 0)
				{
					goto __obf_state_1057_53;
				}
				goto IL_028b;
			__obf_state_1057_50:
				((CSvrConstant)(this)).VIDEODEFAULTSECRETKEY = (string)(((CSvrConstant)(other)).VIDEODEFAULTSECRETKEY);
				goto IL_0590;
			__obf_state_1057_15:
				if (((CSvrConstant)(other)).DAILYCLEARHOUR != 0)
				{
					goto __obf_state_1057_37;
				}
				goto IL_0800;
			__obf_state_1057_1:
				((CSvrConstant)(this)).BANCHANGEROLENAMEFOREVER = (string)(((CSvrConstant)(other)).BANCHANGEROLENAMEFOREVER);
				goto IL_0585;
			__obf_state_1057_29:
				if (((CSvrConstant)(other)).SECSCENEIDPrivateChat != 0)
				{
					goto __obf_state_1057_16;
				}
				goto IL_019b;
			__obf_state_1057_24:
				((CSvrConstant)(this)).IDIPMAILAQADDRESS = (string)(((CSvrConstant)(other)).IDIPMAILAQADDRESS);
				goto IL_0515;
			__obf_state_1057_21:
				((CSvrConstant)(this)).DAILYCLEARMIN = (((CSvrConstant)(other)).DAILYCLEARMIN);
				goto IL_04e9;
			__obf_state_1057_34:
				if (((CSvrConstant)(other)).SECSCENEIDRename != 0)
				{
					goto __obf_state_1057_58;
				}
				goto IL_0876;
			__obf_state_1057_23:
				((CSvrConstant)(this)).WEEKCLEARMIN = (((CSvrConstant)(other)).WEEKCLEARMIN);
				goto IL_050a;
			__obf_state_1057_2:
				if (((CSvrConstant)(other)).WEEKCLEARHOUR != 0)
				{
					goto __obf_state_1057_52;
				}
				goto IL_020f;
			__obf_state_1057_55:
				((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMAX = (((CSvrConstant)(other)).DELAYSHOWSTREAMERSTATUSMAX);
				goto IL_05b6;
			__obf_state_1057_39:
				((CSvrConstant)(this)).WEEKCLEARDAY = (((CSvrConstant)(other)).WEEKCLEARDAY);
				goto IL_03e4;
			__obf_state_1057_28:
				if (((CSvrConstant)(other)).MATCHARENASEARCHWINPERCENTCOUNT != 0)
				{
					goto __obf_state_1057_48;
				}
				goto IL_0456;
			__obf_state_1057_45:
				((CSvrConstant)(this)).ITEMBAGFULLMAILCONTENT = (string)(((CSvrConstant)(other)).ITEMBAGFULLMAILCONTENT);
				goto IL_0995;
			__obf_state_1057_26:
				if (((CSvrConstant)(other)).SECSCENEIDCreatName != 0)
				{
					goto __obf_state_1057_3;
				}
				goto IL_069e;
			__obf_state_1057_40:
				if (((CSvrConstant)(other)).BANCHANGEROLENAMEFOREVER.Length != 0)
				{
					goto __obf_state_1057_1;
				}
				goto IL_0585;
			__obf_state_1057_43:
				if (((CSvrConstant)(other)).SECSCENEIDRenameTeamTips != 0)
				{
					goto __obf_state_1057_18;
				}
				goto IL_02ff;
			__obf_state_1057_25:
				if (((CSvrConstant)(other)).BANCHANGEROLENAMEMSG.Length != 0)
				{
					goto __obf_state_1057_38;
				}
				goto IL_06cf;
			__obf_state_1057_31:
				((CSvrConstant)(this)).SECSCENEIDACTSendBless = (((CSvrConstant)(other)).SECSCENEIDACTSendBless);
				goto IL_0190;
			__obf_state_1057_20:
				if (((CSvrConstant)(other)).DAILYCLEARMIN != 0)
				{
					goto __obf_state_1057_21;
				}
				goto IL_04e9;
			__obf_state_1057_9:
				if (((CSvrConstant)(other)).BANLOGINMSG.Length != 0)
				{
					goto __obf_state_1057_32;
				}
				goto IL_04de;
			__obf_state_1057_0:
				((CSvrConstant)(this)).IDIPMAILAQSENDER = (string)(((CSvrConstant)(other)).IDIPMAILAQSENDER);
				goto IL_01de;
			__obf_state_1057_12:
				if (((CSvrConstant)(other)).VIDEODEFAULTSECRETKEY.Length != 0)
				{
					goto __obf_state_1057_50;
				}
				goto IL_0590;
			__obf_state_1057_11:
				if (((CSvrConstant)(other)).DELAYSHOWSTREAMERSTATUSMIN != 0)
				{
					goto __obf_state_1057_35;
				}
				goto IL_0520;
			__obf_state_1057_33:
				if (((CSvrConstant)(other)).ITEMBAGFULLMAILCONTENT.Length != 0)
				{
					goto __obf_state_1057_45;
				}
				goto IL_0995;
			__obf_state_1057_17:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_050a:
				goto __obf_state_1057_59;
			IL_08fb:
				goto __obf_state_1057_51;
			IL_028b:
				goto __obf_state_1057_43;
			IL_0520:
				goto __obf_state_1057_57;
			IL_0995:
				goto __obf_state_1057_15;
			IL_02f4:
				goto __obf_state_1057_25;
			IL_0515:
				goto __obf_state_1057_10;
			IL_04e9:
				goto __obf_state_1057_47;
			IL_0585:
				goto __obf_state_1057_28;
			IL_069e:
				goto __obf_state_1057_34;
			IL_0590:
				goto __obf_state_1057_8;
			IL_06cf:
				goto __obf_state_1057_40;
			IL_0800:
				goto __obf_state_1057_20;
			IL_0876:
				goto __obf_state_1057_41;
			IL_0456:
				goto __obf_state_1057_27;
			IL_04ff:
				goto __obf_state_1057_11;
			IL_0640:
				goto __obf_state_1057_33;
			IL_0204:
				goto __obf_state_1057_29;
			IL_03e4:
				goto __obf_state_1057_2;
			IL_019b:
				goto __obf_state_1057_26;
			IL_0715:
				goto __obf_state_1057_46;
			IL_05b6:
				goto __obf_state_1057_12;
			IL_098a:
				goto __obf_state_1057_4;
			IL_0190:
				goto __obf_state_1057_9;
			IL_04de:
				goto __obf_state_1057_6;
			IL_02ff:
				goto __obf_state_1057_49;
			IL_01de:
				goto __obf_state_1057_62;
			IL_021a:
				goto __obf_state_1057_61;
			IL_020f:
				goto __obf_state_1057_7;
			IL_05ff:
				goto __obf_state_1057_56;
			IL_06a9:
				goto __obf_state_1057_17;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 76:
						((CSvrConstant)(this)).MATCHINITMATCHSCORE = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 40:
						if (num2 != (uint)(88))
						{
							goto IL_093e;
						}
						num = 53;
						continue;
					case 54:
						((CSvrConstant)(this)).ITEMBAGFULLMAILCONTENT = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 27:
						if (num2 != (uint)(120))
						{
							goto IL_093e;
						}
						num = 46;
						continue;
					case 4:
						num = ((num2 != (uint)34) ? 2 : 9);
						continue;
					case 33:
						((CSvrConstant)(this)).ACTREWARDMAILTEMPLATEID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						((CSvrConstant)(this)).BANCHANGEROLENAMEMSG = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						((CSvrConstant)(this)).VIDEODEFAULTSECRETKEY = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 68:
						((CSvrConstant)(this)).MATCHARENAMATCHCOUNTEVERYLOOP = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						((CSvrConstant)(this)).MATCHARENASEARCHWINPERCENTCOUNT = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 72:
						if (num2 != (uint)170)
						{
							goto IL_093e;
						}
						num = 17;
						continue;
					case 15:
						num = ((num2 > (uint)104) ? 43 : 49);
						continue;
					case 75:
						((CSvrConstant)(this)).DAILYCLEARHOUR = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((CSvrConstant)(this)).IDIPMAILSENDER = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 63:
						((CSvrConstant)(this)).SECSCENEIDACTSendBless = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 70:
						num = ((num2 != (uint)(224)) ? 11 : 6);
						continue;
					case 47:
						num = ((num2 <= (uint)ExprUtility.Add((44239451), (-44239235))) ? 51 : 58);
						continue;
					case 36:
						if (num2 != (uint)184)
						{
							goto IL_093e;
						}
						num = 32;
						continue;
					case 38:
						num = ((num2 > (uint)(42)) ? 73 : 4);
						continue;
					case 35:
						num = ((num2 <= (uint)(154)) ? 64 : 20);
						continue;
					case 61:
						num = ((num2 != (uint)162) ? 72 : 60);
						continue;
					case 69:
						num = ((num2 == (uint)(128)) ? 30 : 74);
						continue;
					case 39:
						if (num2 == (uint)(248))
						{
							num = 31;
							continue;
						}
						goto IL_093e;
					case 56:
						if (num2 != (uint)(154))
						{
							goto IL_093e;
						}
						num = 57;
						continue;
					case 66:
						if (num2 != (uint)72)
						{
							goto IL_093e;
						}
						num = 18;
						continue;
					case 24:
						((CSvrConstant)(this)).BANCHANGEROLENAMEFOREVER = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 55:
						num = ((num2 > (uint)(26)) ? 38 : 67);
						continue;
					case 23:
						num = ((num2 == (uint)192) ? 68 : 59);
						continue;
					case 62:
						if (num2 == (uint)(26))
						{
							num = 19;
							continue;
						}
						goto IL_093e;
					case 21:
						((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMIN = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 49:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 42 : 48);
						continue;
					case 37:
						((CSvrConstant)(this)).LADDERBEGINHOUR = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)(42))
						{
							goto IL_093e;
						}
						num = 71;
						continue;
					case 1:
						((CSvrConstant)(this)).SECSCENEIDCreatName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)240) ? 39 : 37);
						continue;
					case 52:
						((CSvrConstant)(this)).DAILYCLEARMIN = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						((CSvrConstant)(this)).LADDERENDHOUR = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 67:
						num = ((num2 != (uint)(10)) ? 7 : 13);
						continue;
					case 16:
						num = ((num2 != (uint)80) ? 40 : 77);
						continue;
					case 22:
						num = ((num2 != (uint)(178)) ? 36 : 24);
						continue;
					case 45:
						num = ((num2 <= (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 44 : 15);
						continue;
					case 11:
						if (num2 != (uint)234)
						{
							goto IL_093e;
						}
						num = 3;
						continue;
					case 26:
						num = ((num2 != (uint)64) ? 66 : 52);
						continue;
					case 44:
						num = ((num2 > (uint)72) ? 16 : 26);
						continue;
					case 41:
						num = ((num2 <= (uint)184) ? 35 : 47);
						continue;
					case 28:
						num = ((num2 <= (uint)56) ? 55 : 45);
						continue;
					case 25:
						if (num2 != (uint)56)
						{
							goto IL_093e;
						}
						num = 75;
						continue;
					case 20:
						num = ((num2 <= (uint)170) ? 61 : 22);
						continue;
					case 9:
						((CSvrConstant)(this)).IDIPMAILAQADDRESS = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 42:
						((CSvrConstant)(this)).SECSCENEIDDanmaku = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)(208)) ? 8 : 33);
						continue;
					case 57:
						((CSvrConstant)(this)).BANLOGINMSG = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 65:
						num = ((num2 == (uint)ExprUtility.Add((-1954998829), (1954998973))) ? 63 : 56);
						continue;
					case 46:
						((CSvrConstant)(this)).SECSCENEIDRename = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((CSvrConstant)(this)).SECSCENEIDRenameTeamTips = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((CSvrConstant)(this)).DELAYSHOWSTREAMERSTATUSMAX = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((CSvrConstant)(this)).WEEKCLEARDAY = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 77:
						((CSvrConstant)(this)).WEEKCLEARHOUR = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 53:
						((CSvrConstant)(this)).WEEKCLEARMIN = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((CSvrConstant)(this)).IDIPMAILAQSENDER = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 30:
						((CSvrConstant)(this)).SECSCENEIDCreatTeamTips = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 58:
						num = ((num2 <= (uint)234) ? 70 : 0);
						continue;
					case 51:
						num = ((num2 > (uint)(200)) ? 5 : 23);
						continue;
					case 48:
						if (num2 == (uint)104)
						{
							num = 29;
							continue;
						}
						goto IL_093e;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 34;
							continue;
						}
						return;
					case 50:
						((CSvrConstant)(this)).IDIPMAILADDRESS = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 43:
						num = ((num2 == (uint)(112)) ? 1 : 27);
						continue;
					case 74:
						if (num2 == (uint)ExprUtility.Add((1094467435), (-1094467299)))
						{
							num = 14;
							continue;
						}
						goto IL_093e;
					case 29:
						((CSvrConstant)(this)).SECSCENEIDPrivateChat = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 64:
						num = ((num2 <= (uint)ExprUtility.Add((1094467435), (-1094467299))) ? 69 : 65);
						continue;
					case 60:
						((CSvrConstant)(this)).BANLOGINFOREVERMSG = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 59:
						if (num2 != (uint)ExprUtility.Multiply((-1222258517), (-646131112)))
						{
							goto IL_093e;
						}
						num = 76;
						continue;
					case 71:
						((CSvrConstant)(this)).ITEMBAGFULLMAILTITLE = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 8:
						if (num2 != (uint)(216))
						{
							goto IL_093e;
						}
						num = 21;
						continue;
					case 73:
						num = ((num2 == (uint)(50)) ? 54 : 25);
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((-171522565), (171522685))) ? 28 : 41);
						continue;
					case 7:
						{
							num = ((num2 == (uint)18) ? 50 : 62);
							continue;
						}
						IL_093e:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
