namespace Obfuz.EncryptionVM
{
	public class GeneratedEncryptionVirtualMachine : EncryptorBase
	{
		private const int kOpCodeBits = 8;

		private const int kOpCodeCount = 256;

		private const int kOpCodeMask = 255;

		private readonly int[] _secretKey;

		public override int OpCodeCount => 256;

		public GeneratedEncryptionVirtualMachine(byte[] secretKey)
		{
			_secretKey = EncryptorBase.ConvertToIntKey(secretKey);
		}

		public override int Encrypt(int value, int opts, int salt)
		{
			uint num = (uint)opts;
			uint num2 = 0u;
			while (num != 0)
			{
				uint num3 = num & 0xFF;
				num2 <<= 8;
				num2 |= num3;
				num >>= 8;
			}
			while (num2 != 0)
			{
				uint opCode = num2 & 0xFF;
				value = ExecuteEncrypt(value, (int)opCode, salt);
				num2 >>= 8;
			}
			return value;
		}

		public override int Decrypt(int value, int opts, int salt)
		{
			for (uint num = (uint)opts; num != 0; num >>= 8)
			{
				uint opCode = num & 0xFF;
				value = ExecuteDecrypt(value, (int)opCode, salt);
			}
			return value;
		}

		private int ExecuteEncrypt(int value, int opCode, int salt)
		{
			switch (opCode)
			{
			case 0:
				value = value * 598188269 + _secretKey[84] + salt;
				return value;
			case 1:
			{
				value = value * 1350058129 + _secretKey[136];
				int num365 = value << 4;
				uint num366 = (uint)value >> 28;
				value = num365 | (int)num366;
				value ^= 0x6C536C05 ^ salt;
				return value;
			}
			case 2:
			{
				value = value * -1144218503 + _secretKey[246];
				value ^= -1498541961 ^ salt;
				int num363 = value << 5;
				uint num364 = (uint)value >> 27;
				value = num363 | (int)num364;
				return value;
			}
			case 3:
			{
				value += -1207833585 + _secretKey[26];
				int num361 = value;
				uint num362 = (uint)value;
				value = num361 | (int)num362;
				value ^= 0x1C0C97E ^ salt;
				return value;
			}
			case 4:
			{
				int num359 = value << 18;
				uint num360 = (uint)value >> 14;
				value = (int)(((uint)num359 | num360) ^ (uint)_secretKey[85]) + salt;
				return value;
			}
			case 5:
			{
				value = value * -1447238259 + _secretKey[165];
				value ^= 0x5228B1E ^ salt;
				int num357 = value;
				uint num358 = (uint)value;
				value = num357 | (int)num358;
				return value;
			}
			case 6:
			{
				value += -1856354856 + _secretKey[178];
				int num355 = value << 29;
				uint num356 = (uint)value >> 3;
				value = num355 | (int)num356;
				value ^= -1262500500 ^ salt;
				return value;
			}
			case 7:
				value = ((value ^ _secretKey[53]) + salt) ^ 0x27AA2F45;
				return value;
			case 8:
			{
				value ^= -1044567439 ^ salt;
				value = value * -1860181607 + _secretKey[206];
				int num353 = value << 16;
				uint num354 = (uint)value >> 16;
				value = num353 | (int)num354;
				return value;
			}
			case 9:
				value = value * 522878123 + _secretKey[196] + salt;
				return value;
			case 10:
			{
				value ^= -755609206 ^ salt;
				value += -1035239660 + _secretKey[199];
				int num351 = value << 10;
				uint num352 = (uint)value >> 22;
				value = num351 | (int)num352;
				return value;
			}
			case 11:
				value = ((value + _secretKey[89]) ^ salt) + -1177184477;
				return value;
			case 12:
			{
				int num349 = value << 29;
				uint num350 = (uint)value >> 3;
				value = (int)(((uint)num349 | num350) ^ (uint)_secretKey[23]) + salt;
				return value;
			}
			case 13:
			{
				value ^= -1510419150 ^ salt;
				value = value * -93709937 + _secretKey[68];
				int num347 = value << 19;
				uint num348 = (uint)value >> 13;
				value = num347 | (int)num348;
				return value;
			}
			case 14:
			{
				value = value * 2015893433 + _secretKey[156];
				int num345 = value << 6;
				uint num346 = (uint)value >> 26;
				value = num345 | (int)num346;
				value ^= -1134639492 ^ salt;
				return value;
			}
			case 15:
			{
				int num343 = value << 7;
				uint num344 = (uint)value >> 25;
				value = (int)(((uint)num343 | num344) ^ (uint)_secretKey[95]) + salt;
				return value;
			}
			case 16:
			{
				value ^= -759315565 ^ salt;
				value = value * -436699251 + _secretKey[79];
				int num341 = value << 6;
				uint num342 = (uint)value >> 26;
				value = num341 | (int)num342;
				return value;
			}
			case 17:
			{
				value = value * 1266530571 + _secretKey[75];
				int num339 = value << 2;
				uint num340 = (uint)value >> 30;
				value = num339 | (int)num340;
				value ^= -3885258 ^ salt;
				return value;
			}
			case 18:
			{
				value = value * -259404705 + _secretKey[153];
				value ^= 0x47FABA0B ^ salt;
				int num337 = value << 9;
				uint num338 = (uint)value >> 23;
				value = num337 | (int)num338;
				return value;
			}
			case 19:
			{
				value = value * 1042624059 + _secretKey[86];
				int num335 = value << 11;
				uint num336 = (uint)value >> 21;
				value = num335 | (int)num336;
				value ^= 0x2F40B213 ^ salt;
				return value;
			}
			case 20:
				value = ((value + _secretKey[194]) ^ salt) + -512520382;
				return value;
			case 21:
				value = ((value ^ _secretKey[195]) + salt) ^ -1864951858;
				return value;
			case 22:
			{
				int num333 = value << 15;
				uint num334 = (uint)value >> 17;
				value = (int)(((uint)num333 | num334) ^ (uint)_secretKey[2]) + salt;
				return value;
			}
			case 23:
				value = value * -463118297 + _secretKey[203] + salt;
				return value;
			case 24:
				value = ((value + _secretKey[110]) ^ salt) + 2026667919;
				return value;
			case 25:
			{
				value += 848657810 + _secretKey[133];
				value ^= 0x176842D5 ^ salt;
				int num331 = value << 15;
				uint num332 = (uint)value >> 17;
				value = num331 | (int)num332;
				return value;
			}
			case 26:
			{
				int num329 = value << 5;
				uint num330 = (uint)value >> 27;
				value = (int)(((uint)num329 | num330) ^ (uint)_secretKey[93]) + salt;
				return value;
			}
			case 27:
			{
				value ^= 0x4D2AFA9E ^ salt;
				value += 1284012732 + _secretKey[58];
				int num327 = value << 30;
				uint num328 = (uint)value >> 2;
				value = num327 | (int)num328;
				return value;
			}
			case 28:
			{
				value ^= -1438081752 ^ salt;
				value = value * -1171400509 + _secretKey[138];
				int num325 = value << 29;
				uint num326 = (uint)value >> 3;
				value = num325 | (int)num326;
				return value;
			}
			case 29:
			{
				int num323 = value << 6;
				uint num324 = (uint)value >> 26;
				value = (int)(((uint)num323 | num324) ^ (uint)_secretKey[240]) + salt;
				return value;
			}
			case 30:
			{
				value = value * 1892661727 + _secretKey[215];
				int num321 = value << 24;
				uint num322 = (uint)value >> 8;
				value = num321 | (int)num322;
				value ^= 0x5F0B948D ^ salt;
				return value;
			}
			case 31:
			{
				int num319 = value << 19;
				uint num320 = (uint)value >> 13;
				value = (int)(((uint)num319 | num320) ^ (uint)_secretKey[49]) + salt;
				return value;
			}
			case 32:
			{
				value ^= 0xD7B6F1F ^ salt;
				value += -1038657413 + _secretKey[247];
				int num317 = value << 17;
				uint num318 = (uint)value >> 15;
				value = num317 | (int)num318;
				return value;
			}
			case 33:
			{
				value ^= -484591087 ^ salt;
				value += 459902223 + _secretKey[252];
				int num315 = value << 23;
				uint num316 = (uint)value >> 9;
				value = num315 | (int)num316;
				return value;
			}
			case 34:
			{
				value = value * -1382643267 + _secretKey[211];
				value ^= 0x46B64B6C ^ salt;
				int num313 = value << 14;
				uint num314 = (uint)value >> 18;
				value = num313 | (int)num314;
				return value;
			}
			case 35:
			{
				value ^= 0x62D53F1D ^ salt;
				value += -283413931 + _secretKey[235];
				int num311 = value << 15;
				uint num312 = (uint)value >> 17;
				value = num311 | (int)num312;
				return value;
			}
			case 36:
				value = ((value ^ _secretKey[90]) + salt) ^ -1892941953;
				return value;
			case 37:
			{
				value ^= -1297440001 ^ salt;
				value = value * -1166749617 + _secretKey[111];
				int num309 = value << 31;
				uint num310 = (uint)value >> 1;
				value = num309 | (int)num310;
				return value;
			}
			case 38:
			{
				value = value * -375439505 + _secretKey[213];
				int num307 = value << 31;
				uint num308 = (uint)value >> 1;
				value = num307 | (int)num308;
				value ^= 0x50A78FC6 ^ salt;
				return value;
			}
			case 39:
			{
				value ^= -934836680 ^ salt;
				value += 873171360 + _secretKey[72];
				int num305 = value << 20;
				uint num306 = (uint)value >> 12;
				value = num305 | (int)num306;
				return value;
			}
			case 40:
			{
				value = value * 1427441479 + _secretKey[140];
				value ^= -28088263 ^ salt;
				int num303 = value << 18;
				uint num304 = (uint)value >> 14;
				value = num303 | (int)num304;
				return value;
			}
			case 41:
			{
				value += 969234286 + _secretKey[116];
				int num301 = value << 1;
				uint num302 = (uint)value >> 31;
				value = num301 | (int)num302;
				value ^= -312111197 ^ salt;
				return value;
			}
			case 42:
				value = value * -1130955295 + _secretKey[29] + salt;
				return value;
			case 43:
			{
				int num299 = value << 28;
				uint num300 = (uint)value >> 4;
				value = (int)(((uint)num299 | num300) ^ (uint)_secretKey[1]) + salt;
				return value;
			}
			case 44:
			{
				int num297 = value << 4;
				uint num298 = (uint)value >> 28;
				value = (int)(((uint)num297 | num298) ^ (uint)_secretKey[184]) + salt;
				return value;
			}
			case 45:
			{
				value = value * -1782633617 + _secretKey[199];
				value ^= 0x3FA9575C ^ salt;
				int num295 = value << 18;
				uint num296 = (uint)value >> 14;
				value = num295 | (int)num296;
				return value;
			}
			case 46:
			{
				value ^= 0xBB27987 ^ salt;
				value = value * -1852817781 + _secretKey[200];
				int num293 = value << 1;
				uint num294 = (uint)value >> 31;
				value = num293 | (int)num294;
				return value;
			}
			case 47:
			{
				value = value * -50587953 + _secretKey[10];
				value ^= -1964107221 ^ salt;
				int num291 = value << 7;
				uint num292 = (uint)value >> 25;
				value = num291 | (int)num292;
				return value;
			}
			case 48:
			{
				value = value * 1216851115 + _secretKey[238];
				value ^= -38668552 ^ salt;
				int num289 = value << 18;
				uint num290 = (uint)value >> 14;
				value = num289 | (int)num290;
				return value;
			}
			case 49:
				value = value * -2133817615 + _secretKey[172] + salt;
				return value;
			case 50:
			{
				value += 1412414820 + _secretKey[219];
				value ^= -2098495662 ^ salt;
				int num287 = value << 11;
				uint num288 = (uint)value >> 21;
				value = num287 | (int)num288;
				return value;
			}
			case 51:
			{
				int num285 = value << 10;
				uint num286 = (uint)value >> 22;
				value = (int)(((uint)num285 | num286) ^ (uint)_secretKey[97]) + salt;
				return value;
			}
			case 52:
			{
				value = value * -1791837593 + _secretKey[63];
				int num283 = value << 24;
				uint num284 = (uint)value >> 8;
				value = num283 | (int)num284;
				value ^= -21948406 ^ salt;
				return value;
			}
			case 53:
			{
				int num281 = value << 7;
				uint num282 = (uint)value >> 25;
				value = (int)(((uint)num281 | num282) ^ (uint)_secretKey[221]) + salt;
				return value;
			}
			case 54:
				value = value * -1220403071 + _secretKey[96] + salt;
				return value;
			case 55:
			{
				value = value * -867896207 + _secretKey[29];
				int num279 = value << 29;
				uint num280 = (uint)value >> 3;
				value = num279 | (int)num280;
				value ^= -1022882984 ^ salt;
				return value;
			}
			case 56:
			{
				value ^= 0x7E7C55EA ^ salt;
				value = value * 957274637 + _secretKey[235];
				int num277 = value << 12;
				uint num278 = (uint)value >> 20;
				value = num277 | (int)num278;
				return value;
			}
			case 57:
			{
				value += -503448718 + _secretKey[175];
				int num275 = value << 21;
				uint num276 = (uint)value >> 11;
				value = num275 | (int)num276;
				value ^= -720824840 ^ salt;
				return value;
			}
			case 58:
				value = value * -280528271 + _secretKey[231] + salt;
				return value;
			case 59:
			{
				int num273 = value << 19;
				uint num274 = (uint)value >> 13;
				value = (int)(((uint)num273 | num274) ^ (uint)_secretKey[75]) + salt;
				return value;
			}
			case 60:
			{
				value = value * -1403438719 + _secretKey[171];
				int num271 = value << 27;
				uint num272 = (uint)value >> 5;
				value = num271 | (int)num272;
				value ^= 0x54AED587 ^ salt;
				return value;
			}
			case 61:
			{
				value ^= 0x516F5E53 ^ salt;
				value = value * -1583570963 + _secretKey[84];
				int num269 = value << 15;
				uint num270 = (uint)value >> 17;
				value = num269 | (int)num270;
				return value;
			}
			case 62:
			{
				value = value * 24444809 + _secretKey[132];
				value ^= -1974823163 ^ salt;
				int num267 = value << 6;
				uint num268 = (uint)value >> 26;
				value = num267 | (int)num268;
				return value;
			}
			case 63:
			{
				int num265 = value << 22;
				uint num266 = (uint)value >> 10;
				value = (int)(((uint)num265 | num266) ^ (uint)_secretKey[119]) + salt;
				return value;
			}
			case 64:
				value = ((value ^ _secretKey[15]) + salt) ^ 0x4B3DE3D0;
				return value;
			case 65:
				value = ((value + _secretKey[126]) ^ salt) + 1780280992;
				return value;
			case 66:
			{
				value = value * -1871888237 + _secretKey[85];
				value ^= -1198162446 ^ salt;
				int num263 = value << 13;
				uint num264 = (uint)value >> 19;
				value = num263 | (int)num264;
				return value;
			}
			case 67:
				value = value * 931252767 + _secretKey[128] + salt;
				return value;
			case 68:
			{
				int num261 = value << 24;
				uint num262 = (uint)value >> 8;
				value = (int)(((uint)num261 | num262) ^ (uint)_secretKey[178]) + salt;
				return value;
			}
			case 69:
				value = ((value ^ _secretKey[61]) + salt) ^ 0x6250426C;
				return value;
			case 70:
			{
				value = value * -100486091 + _secretKey[83];
				int num259 = value << 17;
				uint num260 = (uint)value >> 15;
				value = num259 | (int)num260;
				value ^= 0x329D5699 ^ salt;
				return value;
			}
			case 71:
			{
				int num257 = value << 16;
				uint num258 = (uint)value >> 16;
				value = (int)(((uint)num257 | num258) ^ (uint)_secretKey[169]) + salt;
				return value;
			}
			case 72:
			{
				value ^= 0x3FACC4C4 ^ salt;
				value += -2092062916 + _secretKey[138];
				int num255 = value << 20;
				uint num256 = (uint)value >> 12;
				value = num255 | (int)num256;
				return value;
			}
			case 73:
				value = value * -729679733 + _secretKey[34] + salt;
				return value;
			case 74:
			{
				value = value * -1624925351 + _secretKey[30];
				int num253 = value << 29;
				uint num254 = (uint)value >> 3;
				value = num253 | (int)num254;
				value ^= -145743337 ^ salt;
				return value;
			}
			case 75:
			{
				value = value * -1768166349 + _secretKey[142];
				int num251 = value << 4;
				uint num252 = (uint)value >> 28;
				value = num251 | (int)num252;
				value ^= 0x10BED2D3 ^ salt;
				return value;
			}
			case 76:
				value = value * -1708700487 + _secretKey[156] + salt;
				return value;
			case 77:
			{
				value += 314625916 + _secretKey[192];
				int num249 = value << 7;
				uint num250 = (uint)value >> 25;
				value = num249 | (int)num250;
				value ^= 0x3150155F ^ salt;
				return value;
			}
			case 78:
				value = value * 875189907 + _secretKey[141] + salt;
				return value;
			case 79:
			{
				value += 1607953190 + _secretKey[133];
				value ^= -11549173 ^ salt;
				int num247 = value << 11;
				uint num248 = (uint)value >> 21;
				value = num247 | (int)num248;
				return value;
			}
			case 80:
			{
				value ^= -1454482890 ^ salt;
				value += 687186546 + _secretKey[95];
				int num245 = value << 25;
				uint num246 = (uint)value >> 7;
				value = num245 | (int)num246;
				return value;
			}
			case 81:
				value = ((value ^ _secretKey[195]) + salt) ^ 0x3091C9A9;
				return value;
			case 82:
			{
				value += 1998643542 + _secretKey[171];
				int num243 = value << 19;
				uint num244 = (uint)value >> 13;
				value = num243 | (int)num244;
				value ^= 0xCB6DB26 ^ salt;
				return value;
			}
			case 83:
			{
				value += 542686146 + _secretKey[249];
				int num241 = value << 14;
				uint num242 = (uint)value >> 18;
				value = num241 | (int)num242;
				value ^= -696314173 ^ salt;
				return value;
			}
			case 84:
			{
				value += 1734820207 + _secretKey[2];
				int num239 = value << 9;
				uint num240 = (uint)value >> 23;
				value = num239 | (int)num240;
				value ^= 0x7137F27 ^ salt;
				return value;
			}
			case 85:
				value = ((value ^ _secretKey[143]) + salt) ^ 0x5C9BBC9A;
				return value;
			case 86:
			{
				value += -217984331 + _secretKey[146];
				int num237 = value << 5;
				uint num238 = (uint)value >> 27;
				value = num237 | (int)num238;
				value ^= -1402843691 ^ salt;
				return value;
			}
			case 87:
				value = value * 1078374119 + _secretKey[5] + salt;
				return value;
			case 88:
			{
				value = value * -975647447 + _secretKey[158];
				int num235 = value << 28;
				uint num236 = (uint)value >> 4;
				value = num235 | (int)num236;
				value ^= -2044505542 ^ salt;
				return value;
			}
			case 89:
				value = ((value + _secretKey[40]) ^ salt) + -1213654475;
				return value;
			case 90:
			{
				value ^= -1886972278 ^ salt;
				value = value * 275510141 + _secretKey[206];
				int num233 = value << 6;
				uint num234 = (uint)value >> 26;
				value = num233 | (int)num234;
				return value;
			}
			case 91:
			{
				value += -1724625239 + _secretKey[223];
				int num231 = value << 23;
				uint num232 = (uint)value >> 9;
				value = num231 | (int)num232;
				value ^= -979249928 ^ salt;
				return value;
			}
			case 92:
				value = ((value ^ _secretKey[83]) + salt) ^ -1104541704;
				return value;
			case 93:
				value = ((value ^ _secretKey[31]) + salt) ^ 0x128BC648;
				return value;
			case 94:
			{
				value ^= 0x6F198F7 ^ salt;
				value = value * 13120561 + _secretKey[176];
				int num229 = value << 17;
				uint num230 = (uint)value >> 15;
				value = num229 | (int)num230;
				return value;
			}
			case 95:
			{
				value = value * -1932552195 + _secretKey[87];
				int num227 = value << 2;
				uint num228 = (uint)value >> 30;
				value = num227 | (int)num228;
				value ^= 0x7F29AEBD ^ salt;
				return value;
			}
			case 96:
			{
				value = value * 126641773 + _secretKey[174];
				int num225 = value << 16;
				uint num226 = (uint)value >> 16;
				value = num225 | (int)num226;
				value ^= 0xD71641D ^ salt;
				return value;
			}
			case 97:
			{
				value = value * -1013570837 + _secretKey[175];
				int num223 = value << 1;
				uint num224 = (uint)value >> 31;
				value = num223 | (int)num224;
				value ^= -1703839105 ^ salt;
				return value;
			}
			case 98:
			{
				value ^= -447564571 ^ salt;
				value += -1783079937 + _secretKey[78];
				int num221 = value << 15;
				uint num222 = (uint)value >> 17;
				value = num221 | (int)num222;
				return value;
			}
			case 99:
				value = ((value ^ _secretKey[111]) + salt) ^ -316631669;
				return value;
			case 100:
			{
				value ^= -405694625 ^ salt;
				value = value * 1711408839 + _secretKey[252];
				int num219 = value << 24;
				uint num220 = (uint)value >> 8;
				value = num219 | (int)num220;
				return value;
			}
			case 101:
			{
				value = value * -910384311 + _secretKey[212];
				value ^= -1551058348 ^ salt;
				int num217 = value << 6;
				uint num218 = (uint)value >> 26;
				value = num217 | (int)num218;
				return value;
			}
			case 102:
				value = ((value + _secretKey[18]) ^ salt) + -853736135;
				return value;
			case 103:
				value = ((value + _secretKey[116]) ^ salt) + 1321376878;
				return value;
			case 104:
			{
				value = value * 1039555235 + _secretKey[7];
				int num215 = value;
				uint num216 = (uint)value;
				value = num215 | (int)num216;
				value ^= 0x2049A51D ^ salt;
				return value;
			}
			case 105:
			{
				value += -822594180 + _secretKey[1];
				int num213 = value << 4;
				uint num214 = (uint)value >> 28;
				value = num213 | (int)num214;
				value ^= 0x4621A084 ^ salt;
				return value;
			}
			case 106:
				value = ((value + _secretKey[110]) ^ salt) + -882893600;
				return value;
			case 107:
			{
				value = value * -346726819 + _secretKey[114];
				int num211 = value << 23;
				uint num212 = (uint)value >> 9;
				value = num211 | (int)num212;
				value ^= -1566546809 ^ salt;
				return value;
			}
			case 108:
				value = value * -981516343 + _secretKey[97] + salt;
				return value;
			case 109:
			{
				value ^= -72794161 ^ salt;
				value += 1161425930 + _secretKey[43];
				int num209 = value << 7;
				uint num210 = (uint)value >> 25;
				value = num209 | (int)num210;
				return value;
			}
			case 110:
				value = ((value + _secretKey[238]) ^ salt) + -1619543125;
				return value;
			case 111:
			{
				value ^= 0x45C3C9F2 ^ salt;
				value += -1766468683 + _secretKey[241];
				int num207 = value << 12;
				uint num208 = (uint)value >> 20;
				value = num207 | (int)num208;
				return value;
			}
			case 112:
			{
				value += 251687012 + _secretKey[219];
				value ^= 0x1340E252 ^ salt;
				int num205 = value << 11;
				uint num206 = (uint)value >> 21;
				value = num205 | (int)num206;
				return value;
			}
			case 113:
				value = ((value + _secretKey[97]) ^ salt) + -1049972438;
				return value;
			case 114:
			{
				value ^= -492239002 ^ salt;
				value = value * -1496840897 + _secretKey[216];
				int num203 = value << 10;
				uint num204 = (uint)value >> 22;
				value = num203 | (int)num204;
				return value;
			}
			case 115:
				value = ((value + _secretKey[221]) ^ salt) + -748126329;
				return value;
			case 116:
			{
				value += -441051263 + _secretKey[96];
				value ^= -5933889 ^ salt;
				int num201 = value << 17;
				uint num202 = (uint)value >> 15;
				value = num201 | (int)num202;
				return value;
			}
			case 117:
			{
				value = value * -1850062787 + _secretKey[88];
				int num199 = value << 11;
				uint num200 = (uint)value >> 21;
				value = num199 | (int)num200;
				value ^= 0x206B2EEA ^ salt;
				return value;
			}
			case 118:
				value = value * -747527445 + _secretKey[140] + salt;
				return value;
			case 119:
			{
				int num197 = value << 18;
				uint num198 = (uint)value >> 14;
				value = (int)(((uint)num197 | num198) ^ (uint)_secretKey[175]) + salt;
				return value;
			}
			case 120:
			{
				value = value * 345252089 + _secretKey[57];
				int num195 = value << 16;
				uint num196 = (uint)value >> 16;
				value = num195 | (int)num196;
				value ^= 0x4D84BCE7 ^ salt;
				return value;
			}
			case 121:
			{
				value ^= -547380749 ^ salt;
				value += 678597707 + _secretKey[119];
				int num193 = value << 1;
				uint num194 = (uint)value >> 31;
				value = num193 | (int)num194;
				return value;
			}
			case 122:
			{
				value ^= 0x28BEEFBB ^ salt;
				value = value * -145367929 + _secretKey[191];
				int num191 = value << 19;
				uint num192 = (uint)value >> 13;
				value = num191 | (int)num192;
				return value;
			}
			case 123:
			{
				int num189 = value << 20;
				uint num190 = (uint)value >> 12;
				value = (int)(((uint)num189 | num190) ^ (uint)_secretKey[15]) + salt;
				return value;
			}
			case 124:
			{
				int num187 = value << 8;
				uint num188 = (uint)value >> 24;
				value = (int)(((uint)num187 | num188) ^ (uint)_secretKey[132]) + salt;
				return value;
			}
			case 125:
				value = value * 1436085223 + _secretKey[120] + salt;
				return value;
			case 126:
				value = ((value + _secretKey[197]) ^ salt) + -1374139785;
				return value;
			case 127:
			{
				int num185 = value << 15;
				uint num186 = (uint)value >> 17;
				value = (int)(((uint)num185 | num186) ^ (uint)_secretKey[26]) + salt;
				return value;
			}
			case 128:
			{
				value ^= 0x545B777E ^ salt;
				value += 723646816 + _secretKey[146];
				int num183 = value << 21;
				uint num184 = (uint)value >> 11;
				value = num183 | (int)num184;
				return value;
			}
			case 129:
			{
				value += 1410706317 + _secretKey[165];
				int num181 = value << 30;
				uint num182 = (uint)value >> 2;
				value = num181 | (int)num182;
				value ^= 0x7F187A80 ^ salt;
				return value;
			}
			case 130:
			{
				value ^= 0x4B65EFD8 ^ salt;
				value += -483221582 + _secretKey[93];
				int num179 = value << 12;
				uint num180 = (uint)value >> 20;
				value = num179 | (int)num180;
				return value;
			}
			case 131:
			{
				value += -1872731835 + _secretKey[53];
				value ^= 0x5B4D8553 ^ salt;
				int num177 = value << 17;
				uint num178 = (uint)value >> 15;
				value = num177 | (int)num178;
				return value;
			}
			case 132:
			{
				value += 264114638 + _secretKey[240];
				value ^= 0x12475CA9 ^ salt;
				int num175 = value << 10;
				uint num176 = (uint)value >> 22;
				value = num175 | (int)num176;
				return value;
			}
			case 133:
			{
				value += 824712252 + _secretKey[138];
				int num173 = value << 20;
				uint num174 = (uint)value >> 12;
				value = num173 | (int)num174;
				value ^= -1266414649 ^ salt;
				return value;
			}
			case 134:
			{
				value += -766337246 + _secretKey[35];
				int num171 = value << 25;
				uint num172 = (uint)value >> 7;
				value = num171 | (int)num172;
				value ^= 0x7F2E3F1E ^ salt;
				return value;
			}
			case 135:
			{
				value += -1997614825 + _secretKey[165];
				value ^= 0x64590332 ^ salt;
				int num169 = value << 14;
				uint num170 = (uint)value >> 18;
				value = num169 | (int)num170;
				return value;
			}
			case 136:
			{
				value = value * 278699987 + _secretKey[57];
				value ^= -1305042504 ^ salt;
				int num167 = value << 28;
				uint num168 = (uint)value >> 4;
				value = num167 | (int)num168;
				return value;
			}
			case 137:
			{
				int num165 = value << 28;
				uint num166 = (uint)value >> 4;
				value = (int)(((uint)num165 | num166) ^ (uint)_secretKey[192]) + salt;
				return value;
			}
			case 138:
				value = ((value ^ _secretKey[135]) + salt) ^ 0x663C3A5F;
				return value;
			case 139:
				value = value * 1809423757 + _secretKey[79] + salt;
				return value;
			case 140:
			{
				value += -408450171 + _secretKey[11];
				int num163 = value << 11;
				uint num164 = (uint)value >> 21;
				value = num163 | (int)num164;
				value ^= 0x300F77A2 ^ salt;
				return value;
			}
			case 141:
				value = ((value + _secretKey[95]) ^ salt) + -433941646;
				return value;
			case 142:
			{
				value += 1775820811 + _secretKey[169];
				value ^= 0x7F1AEFC3 ^ salt;
				int num161 = value << 26;
				uint num162 = (uint)value >> 6;
				value = num161 | (int)num162;
				return value;
			}
			case 143:
			{
				value = value * 457346731 + _secretKey[19];
				value ^= 0x6CF7226 ^ salt;
				int num159 = value << 2;
				uint num160 = (uint)value >> 30;
				value = num159 | (int)num160;
				return value;
			}
			case 144:
			{
				value += -650723591 + _secretKey[206];
				int num157 = value << 3;
				uint num158 = (uint)value >> 29;
				value = num157 | (int)num158;
				value ^= -1181275232 ^ salt;
				return value;
			}
			case 145:
				value = value * 1369495811 + _secretKey[169] + salt;
				return value;
			case 146:
				value = ((value ^ _secretKey[154]) + salt) ^ -1297404981;
				return value;
			case 147:
			{
				value = value * 787548271 + _secretKey[181];
				int num155 = value << 18;
				uint num156 = (uint)value >> 14;
				value = num155 | (int)num156;
				value ^= 0x2FC92085 ^ salt;
				return value;
			}
			case 148:
			{
				value += -1933121809 + _secretKey[230];
				value ^= 0x5D662B05 ^ salt;
				int num153 = value << 29;
				uint num154 = (uint)value >> 3;
				value = num153 | (int)num154;
				return value;
			}
			case 149:
			{
				int num151 = value << 30;
				uint num152 = (uint)value >> 2;
				value = (int)(((uint)num151 | num152) ^ (uint)_secretKey[188]) + salt;
				return value;
			}
			case 150:
			{
				int num149 = value << 30;
				uint num150 = (uint)value >> 2;
				value = (int)(((uint)num149 | num150) ^ (uint)_secretKey[53]) + salt;
				return value;
			}
			case 151:
				value = ((value + _secretKey[138]) ^ salt) + -2119615805;
				return value;
			case 152:
			{
				value = value * 1289692111 + _secretKey[102];
				int num147 = value << 16;
				uint num148 = (uint)value >> 16;
				value = num147 | (int)num148;
				value ^= 0xD30A7A9 ^ salt;
				return value;
			}
			case 153:
			{
				value = value * -414757417 + _secretKey[248];
				int num145 = value << 13;
				uint num146 = (uint)value >> 19;
				value = num145 | (int)num146;
				value ^= 0x589D6CF8 ^ salt;
				return value;
			}
			case 154:
				value = value * 1625437745 + _secretKey[72] + salt;
				return value;
			case 155:
			{
				value = value * 1500723835 + _secretKey[247];
				int num143 = value << 17;
				uint num144 = (uint)value >> 15;
				value = num143 | (int)num144;
				value ^= -81016400 ^ salt;
				return value;
			}
			case 156:
			{
				value = value * -939493617 + _secretKey[252];
				int num141 = value << 23;
				uint num142 = (uint)value >> 9;
				value = num141 | (int)num142;
				value ^= -1187848798 ^ salt;
				return value;
			}
			case 157:
			{
				value += 605454035 + _secretKey[108];
				value ^= 0x46AFA5AE ^ salt;
				int num139 = value << 16;
				uint num140 = (uint)value >> 16;
				value = num139 | (int)num140;
				return value;
			}
			case 158:
			{
				value += 2112611413 + _secretKey[235];
				value ^= -451761745 ^ salt;
				int num137 = value << 1;
				uint num138 = (uint)value >> 31;
				value = num137 | (int)num138;
				return value;
			}
			case 159:
				value = ((value ^ _secretKey[229]) + salt) ^ 0x62FC395A;
				return value;
			case 160:
			{
				value = value * 1280312911 + _secretKey[111];
				int num135 = value << 31;
				uint num136 = (uint)value >> 1;
				value = num135 | (int)num136;
				value ^= -431219573 ^ salt;
				return value;
			}
			case 161:
			{
				value ^= 0x62E151D5 ^ salt;
				value = value * 642349663 + _secretKey[198];
				int num133 = value << 28;
				uint num134 = (uint)value >> 4;
				value = num133 | (int)num134;
				return value;
			}
			case 162:
			{
				value += -1278798944 + _secretKey[72];
				int num131 = value << 20;
				uint num132 = (uint)value >> 12;
				value = num131 | (int)num132;
				value ^= 0x2451BB54 ^ salt;
				return value;
			}
			case 163:
			{
				value = value * -1217570675 + _secretKey[57];
				value ^= -1055021038 ^ salt;
				int num129 = value << 26;
				uint num130 = (uint)value >> 6;
				value = num129 | (int)num130;
				return value;
			}
			case 164:
			{
				value = value * 1129428085 + _secretKey[225];
				value ^= 0x52CF29A3 ^ salt;
				int num127 = value << 7;
				uint num128 = (uint)value >> 25;
				value = num127 | (int)num128;
				return value;
			}
			case 165:
			{
				value ^= 0x12F4F61D ^ salt;
				value += -1939584600 + _secretKey[124];
				int num125 = value << 1;
				uint num126 = (uint)value >> 31;
				value = num125 | (int)num126;
				return value;
			}
			case 166:
			{
				value = value * 601748357 + _secretKey[184];
				value ^= 0x7A0BC1E0 ^ salt;
				int num123 = value << 14;
				uint num124 = (uint)value >> 18;
				value = num123 | (int)num124;
				return value;
			}
			case 167:
				value = ((value ^ _secretKey[114]) + salt) ^ -312123044;
				return value;
			case 168:
			{
				value += 1897551751 + _secretKey[139];
				value ^= -1299860280 ^ salt;
				int num121 = value << 1;
				uint num122 = (uint)value >> 31;
				value = num121 | (int)num122;
				return value;
			}
			case 169:
			{
				int num119 = value << 15;
				uint num120 = (uint)value >> 17;
				value = (int)(((uint)num119 | num120) ^ (uint)_secretKey[10]) + salt;
				return value;
			}
			case 170:
				value = value * -1716044921 + _secretKey[60] + salt;
				return value;
			case 171:
			{
				value ^= 0x30EEC0EE ^ salt;
				value = value * 1295924473 + _secretKey[242];
				int num117 = value << 21;
				uint num118 = (uint)value >> 11;
				value = num117 | (int)num118;
				return value;
			}
			case 172:
				value = ((value ^ _secretKey[89]) + salt) ^ 0x36E71DAC;
				return value;
			case 173:
				value = ((value + _secretKey[82]) ^ salt) + -1261901861;
				return value;
			case 174:
			{
				value = value * 1029416329 + _secretKey[42];
				int num115 = value << 1;
				uint num116 = (uint)value >> 31;
				value = num115 | (int)num116;
				value ^= -1758870671 ^ salt;
				return value;
			}
			case 175:
			{
				value ^= -99371457 ^ salt;
				value += 1254595032 + _secretKey[10];
				int num113 = value << 14;
				uint num114 = (uint)value >> 18;
				value = num113 | (int)num114;
				return value;
			}
			case 176:
			{
				value += 1901168605 + _secretKey[131];
				value ^= -2036462975 ^ salt;
				int num111 = value;
				uint num112 = (uint)value;
				value = num111 | (int)num112;
				return value;
			}
			case 177:
			{
				value = value * 383500913 + _secretKey[29];
				int num109 = value << 29;
				uint num110 = (uint)value >> 3;
				value = num109 | (int)num110;
				value ^= -805817000 ^ salt;
				return value;
			}
			case 178:
			{
				value += 28490730 + _secretKey[13];
				value ^= 0x2D7405EB ^ salt;
				int num107 = value << 12;
				uint num108 = (uint)value >> 20;
				value = num107 | (int)num108;
				return value;
			}
			case 179:
			{
				value ^= 0x6C013972 ^ salt;
				value += -41308497 + _secretKey[85];
				int num105 = value << 24;
				uint num106 = (uint)value >> 8;
				value = num105 | (int)num106;
				return value;
			}
			case 180:
				value = ((value ^ _secretKey[231]) + salt) ^ 0x5D337070;
				return value;
			case 181:
			{
				value += -542613261 + _secretKey[75];
				int num103 = value << 23;
				uint num104 = (uint)value >> 9;
				value = num103 | (int)num104;
				value ^= -1148350591 ^ salt;
				return value;
			}
			case 182:
			{
				value += 1462569147 + _secretKey[135];
				value ^= 0x6DD636BF ^ salt;
				int num101 = value << 19;
				uint num102 = (uint)value >> 13;
				value = num101 | (int)num102;
				return value;
			}
			case 183:
			{
				value = value * 934570325 + _secretKey[15];
				value ^= -159244912 ^ salt;
				int num99 = value << 8;
				uint num100 = (uint)value >> 24;
				value = num99 | (int)num100;
				return value;
			}
			case 184:
			{
				int num97 = value << 5;
				uint num98 = (uint)value >> 27;
				value = (int)(((uint)num97 | num98) ^ (uint)_secretKey[230]) + salt;
				return value;
			}
			case 185:
			{
				value += 45305078 + _secretKey[119];
				int num95 = value << 5;
				uint num96 = (uint)value >> 27;
				value = num95 | (int)num96;
				value ^= 0x489FBDD0 ^ salt;
				return value;
			}
			case 186:
			{
				value += 148564506 + _secretKey[160];
				value ^= 0x21CD427E ^ salt;
				int num93 = value;
				uint num94 = (uint)value;
				value = num93 | (int)num94;
				return value;
			}
			case 187:
			{
				int num91 = value << 21;
				uint num92 = (uint)value >> 11;
				value = (int)(((uint)num91 | num92) ^ (uint)_secretKey[242]) + salt;
				return value;
			}
			case 188:
			{
				value = value * -1881635163 + _secretKey[30];
				int num89 = value;
				uint num90 = (uint)value;
				value = num89 | (int)num90;
				value ^= 0x2B878960 ^ salt;
				return value;
			}
			case 189:
			{
				int num87 = value << 18;
				uint num88 = (uint)value >> 14;
				value = (int)(((uint)num87 | num88) ^ (uint)_secretKey[93]) + salt;
				return value;
			}
			case 190:
			{
				int num85 = value << 29;
				uint num86 = (uint)value >> 3;
				value = (int)(((uint)num85 | num86) ^ (uint)_secretKey[69]) + salt;
				return value;
			}
			case 191:
			{
				value ^= 0x57DD0C53 ^ salt;
				value = value * 1888537457 + _secretKey[153];
				int num83 = value << 14;
				uint num84 = (uint)value >> 18;
				value = num83 | (int)num84;
				return value;
			}
			case 192:
				value = ((value + _secretKey[170]) ^ salt) + 1345231273;
				return value;
			case 193:
			{
				int num81 = value << 28;
				uint num82 = (uint)value >> 4;
				value = (int)(((uint)num81 | num82) ^ (uint)_secretKey[138]) + salt;
				return value;
			}
			case 194:
			{
				value += -1649692985 + _secretKey[138];
				int num79 = value << 2;
				uint num80 = (uint)value >> 30;
				value = num79 | (int)num80;
				value ^= -1086752221 ^ salt;
				return value;
			}
			case 195:
			{
				value ^= 0xCE5661E ^ salt;
				value = value * 198928957 + _secretKey[23];
				int num77 = value << 5;
				uint num78 = (uint)value >> 27;
				value = num77 | (int)num78;
				return value;
			}
			case 196:
			{
				value ^= 0x677B2A8E ^ salt;
				value += -922639548 + _secretKey[211];
				int num75 = value << 25;
				uint num76 = (uint)value >> 7;
				value = num75 | (int)num76;
				return value;
			}
			case 197:
			{
				value ^= -1590872932 ^ salt;
				value += -1729078426 + _secretKey[124];
				int num73 = value;
				uint num74 = (uint)value;
				value = num73 | (int)num74;
				return value;
			}
			case 198:
			{
				value += -2086916257 + _secretKey[135];
				value ^= 0x7D3FBC93 ^ salt;
				int num71 = value << 13;
				uint num72 = (uint)value >> 19;
				value = num71 | (int)num72;
				return value;
			}
			case 199:
				value = ((value ^ _secretKey[133]) + salt) ^ -1188487898;
				return value;
			case 200:
				value = value * -165216181 + _secretKey[162] + salt;
				return value;
			case 201:
			{
				value ^= 0x7C6F8472 ^ salt;
				value += -1882888353 + _secretKey[153];
				int num69 = value << 11;
				uint num70 = (uint)value >> 21;
				value = num69 | (int)num70;
				return value;
			}
			case 202:
			{
				value = value * -1941291837 + _secretKey[58];
				int num67 = value << 22;
				uint num68 = (uint)value >> 10;
				value = num67 | (int)num68;
				value ^= -1855365205 ^ salt;
				return value;
			}
			case 203:
				value = value * 2036569383 + _secretKey[66] + salt;
				return value;
			case 204:
			{
				value = value * 795577849 + _secretKey[206];
				value ^= 0x637AC0C3 ^ salt;
				int num65 = value;
				uint num66 = (uint)value;
				value = num65 | (int)num66;
				return value;
			}
			case 205:
				value = value * -1063887357 + _secretKey[169] + salt;
				return value;
			case 206:
			{
				value ^= -387621173 ^ salt;
				value = value * 413706907 + _secretKey[143];
				int num63 = value << 14;
				uint num64 = (uint)value >> 18;
				value = num63 | (int)num64;
				return value;
			}
			case 207:
				value = ((value ^ _secretKey[133]) + salt) ^ -1302837102;
				return value;
			case 208:
			{
				value ^= 0x47A2F1EF ^ salt;
				value = value * -1349002009 + _secretKey[5];
				int num61 = value << 29;
				uint num62 = (uint)value >> 3;
				value = num61 | (int)num62;
				return value;
			}
			case 209:
				value = ((value + _secretKey[188]) ^ salt) + -1698116194;
				return value;
			case 210:
			{
				value ^= 0x38F8C67E ^ salt;
				value += -5412811 + _secretKey[40];
				int num59 = value << 3;
				uint num60 = (uint)value >> 29;
				value = num59 | (int)num60;
				return value;
			}
			case 211:
			{
				value = value * 1209501053 + _secretKey[206];
				value ^= -261186202 ^ salt;
				int num57 = value << 16;
				uint num58 = (uint)value >> 16;
				value = num57 | (int)num58;
				return value;
			}
			case 212:
				value = ((value ^ _secretKey[215]) + salt) ^ 0x56803EDF;
				return value;
			case 213:
				value = ((value + _secretKey[248]) ^ salt) + -48271475;
				return value;
			case 214:
			{
				value = value * -685299407 + _secretKey[72];
				int num55 = value << 31;
				uint num56 = (uint)value >> 1;
				value = num55 | (int)num56;
				value ^= 0x10BB357B ^ salt;
				return value;
			}
			case 215:
			{
				value = value * 1188587057 + _secretKey[176];
				int num53 = value << 17;
				uint num54 = (uint)value >> 15;
				value = num53 | (int)num54;
				value ^= -1507466225 ^ salt;
				return value;
			}
			case 216:
			{
				int num51 = value << 23;
				uint num52 = (uint)value >> 9;
				value = (int)(((uint)num51 | num52) ^ (uint)_secretKey[162]) + salt;
				return value;
			}
			case 217:
				value = ((value ^ _secretKey[108]) + salt) ^ -1329546797;
				return value;
			case 218:
			{
				value ^= 0x32746930 ^ salt;
				value += 1710889501 + _secretKey[85];
				int num49 = value << 11;
				uint num50 = (uint)value >> 21;
				value = num49 | (int)num50;
				return value;
			}
			case 219:
				value = ((value ^ _secretKey[127]) + salt) ^ -339712479;
				return value;
			case 220:
			{
				value ^= -1008587035 ^ salt;
				value += -308188673 + _secretKey[78];
				int num47 = value << 15;
				uint num48 = (uint)value >> 17;
				value = num47 | (int)num48;
				return value;
			}
			case 221:
				value = value * -2016434293 + _secretKey[111] + salt;
				return value;
			case 222:
				value = value * -491329185 + _secretKey[198] + salt;
				return value;
			case 223:
				value = ((value + _secretKey[160]) ^ salt) + -449129672;
				return value;
			case 224:
			{
				value = value * -86469931 + _secretKey[84];
				value ^= -180027834 ^ salt;
				int num45 = value << 12;
				uint num46 = (uint)value >> 20;
				value = num45 | (int)num46;
				return value;
			}
			case 225:
				value = ((value ^ _secretKey[58]) + salt) ^ 0x38631B12;
				return value;
			case 226:
			{
				value += 694016884 + _secretKey[225];
				int num43 = value << 3;
				uint num44 = (uint)value >> 29;
				value = num43 | (int)num44;
				value ^= 0x50865707 ^ salt;
				return value;
			}
			case 227:
			{
				value += -870643939 + _secretKey[168];
				int num41 = value << 28;
				uint num42 = (uint)value >> 4;
				value = num41 | (int)num42;
				value ^= 0x6426A001 ^ salt;
				return value;
			}
			case 228:
			{
				int num39 = value << 4;
				uint num40 = (uint)value >> 28;
				value = (int)(((uint)num39 | num40) ^ (uint)_secretKey[184]) + salt;
				return value;
			}
			case 229:
			{
				value += 1785715822 + _secretKey[199];
				int num37 = value << 28;
				uint num38 = (uint)value >> 4;
				value = num37 | (int)num38;
				value ^= -1727043214 ^ salt;
				return value;
			}
			case 230:
				value = ((value ^ _secretKey[139]) + salt) ^ -1277148537;
				return value;
			case 231:
			{
				value = value * 1298248033 + _secretKey[226];
				value ^= 0x73AF61CF ^ salt;
				int num35 = value << 10;
				uint num36 = (uint)value >> 22;
				value = num35 | (int)num36;
				return value;
			}
			case 232:
			{
				value ^= -879839609 ^ salt;
				value = value * 1286764861 + _secretKey[171];
				int num33 = value << 14;
				uint num34 = (uint)value >> 18;
				value = num33 | (int)num34;
				return value;
			}
			case 233:
				value = ((value + _secretKey[181]) ^ salt) + 328489970;
				return value;
			case 234:
				value = value * -1393808723 + _secretKey[89] + salt;
				return value;
			case 235:
			{
				value ^= 0x4CE3D6DB ^ salt;
				value += -1977097134 + _secretKey[203];
				int num31 = value << 8;
				uint num32 = (uint)value >> 24;
				value = num31 | (int)num32;
				return value;
			}
			case 236:
				value = ((value + _secretKey[113]) ^ salt) + 1890859361;
				return value;
			case 237:
			{
				value += 1045620543 + _secretKey[216];
				int num29 = value << 10;
				uint num30 = (uint)value >> 22;
				value = num29 | (int)num30;
				value ^= 0x557F69CE ^ salt;
				return value;
			}
			case 238:
			{
				value += -1706485027 + _secretKey[131];
				value ^= 0x5EDA0181 ^ salt;
				int num27 = value;
				uint num28 = (uint)value;
				value = num27 | (int)num28;
				return value;
			}
			case 239:
			{
				value += 1271081841 + _secretKey[29];
				value ^= 0x429E4A3D ^ salt;
				int num25 = value << 24;
				uint num26 = (uint)value >> 8;
				value = num25 | (int)num26;
				return value;
			}
			case 240:
			{
				value ^= -842525462 ^ salt;
				value = value * 1426591501 + _secretKey[235];
				int num23 = value << 12;
				uint num24 = (uint)value >> 20;
				value = num23 | (int)num24;
				return value;
			}
			case 241:
				value = ((value + _secretKey[175]) ^ salt) + 1030822002;
				return value;
			case 242:
			{
				value = value * 1176352505 + _secretKey[57];
				int num21 = value << 16;
				uint num22 = (uint)value >> 16;
				value = num21 | (int)num22;
				value ^= 0x3064F2E7 ^ salt;
				return value;
			}
			case 243:
			{
				value += 656680947 + _secretKey[75];
				int num19 = value << 23;
				uint num20 = (uint)value >> 9;
				value = num19 | (int)num20;
				value ^= -1258702719 ^ salt;
				return value;
			}
			case 244:
			{
				value ^= 0x569A5BB ^ salt;
				value = value * -1741148537 + _secretKey[191];
				int num17 = value << 19;
				uint num18 = (uint)value >> 13;
				value = num17 | (int)num18;
				return value;
			}
			case 245:
			{
				value += -532913580 + _secretKey[15];
				int num15 = value << 16;
				uint num16 = (uint)value >> 16;
				value = num15 | (int)num16;
				value ^= 0x5ED4688 ^ salt;
				return value;
			}
			case 246:
			{
				value = value * 1306804229 + _secretKey[230];
				value ^= 0x57B6D078 ^ salt;
				int num13 = value << 22;
				uint num14 = (uint)value >> 10;
				value = num13 | (int)num14;
				return value;
			}
			case 247:
			{
				value ^= 0x73B5FAC5 ^ salt;
				value = value * -939631919 + _secretKey[15];
				int num11 = value << 26;
				uint num12 = (uint)value >> 6;
				value = num11 | (int)num12;
				return value;
			}
			case 248:
			{
				value += 883137918 + _secretKey[96];
				int num9 = value << 18;
				uint num10 = (uint)value >> 14;
				value = num9 | (int)num10;
				value ^= 0x79E59D55 ^ salt;
				return value;
			}
			case 249:
			{
				int num7 = value << 13;
				uint num8 = (uint)value >> 19;
				value = (int)(((uint)num7 | num8) ^ (uint)_secretKey[165]) + salt;
				return value;
			}
			case 250:
				value = ((value + _secretKey[96]) ^ salt) + -394947456;
				return value;
			case 251:
			{
				int num5 = value << 18;
				uint num6 = (uint)value >> 14;
				value = (int)(((uint)num5 | num6) ^ (uint)_secretKey[93]) + salt;
				return value;
			}
			case 252:
				value = ((value + _secretKey[69]) ^ salt) + 1917332797;
				return value;
			case 253:
			{
				value += 1006809939 + _secretKey[113];
				value ^= -1509317223 ^ salt;
				int num3 = value << 14;
				uint num4 = (uint)value >> 18;
				value = num3 | (int)num4;
				return value;
			}
			case 254:
			{
				int num = value << 9;
				uint num2 = (uint)value >> 23;
				value = (int)(((uint)num | num2) ^ (uint)_secretKey[170]) + salt;
				return value;
			}
			case 255:
				value = ((value + _secretKey[138]) ^ salt) + 683715132;
				return value;
			default:
				throw new Exception($"Invalid opCode:{opCode}");
			}
		}

		private int ExecuteDecrypt(int value, int opCode, int salt)
		{
			switch (opCode)
			{
			case 0:
				value = (value - _secretKey[84] - salt) * -1954824987;
				return value;
			case 1:
			{
				value ^= 0x6C536C05 ^ salt;
				int num398 = value >>> 4;
				uint num399 = (uint)(value << 28);
				value = num398 | (int)num399;
				value = (value - _secretKey[136]) * -2114748303;
				return value;
			}
			case 2:
			{
				int num396 = value >>> 5;
				uint num397 = (uint)(value << 27);
				value = num396 | (int)num397;
				value ^= -1498541961 ^ salt;
				value = (value - _secretKey[246]) * -203485751;
				return value;
			}
			case 3:
			{
				value ^= 0x1C0C97E ^ salt;
				int num394 = value;
				uint num395 = (uint)value;
				value = num394 | (int)num395;
				value -= -1207833585 + _secretKey[26];
				return value;
			}
			case 4:
			{
				int num391 = (value - salt) ^ _secretKey[85];
				uint num392 = (uint)num391 >> 18;
				uint num393 = (uint)(num391 << 14);
				value = (int)(num392 | num393);
				return value;
			}
			case 5:
			{
				int num389 = value;
				uint num390 = (uint)value;
				value = num389 | (int)num390;
				value ^= 0x5228B1E ^ salt;
				value = (value - _secretKey[165]) * -327424699;
				return value;
			}
			case 6:
			{
				value ^= -1262500500 ^ salt;
				int num387 = value >>> 29;
				uint num388 = (uint)(value << 3);
				value = num387 | (int)num388;
				value -= -1856354856 + _secretKey[178];
				return value;
			}
			case 7:
				value = ((value ^ 0x27AA2F45) - salt) ^ _secretKey[53];
				return value;
			case 8:
			{
				int num385 = value >>> 16;
				uint num386 = (uint)(value << 16);
				value = num385 | (int)num386;
				value = (value - _secretKey[206]) * -1476140375;
				value ^= -1044567439 ^ salt;
				return value;
			}
			case 9:
				value = (value - _secretKey[196] - salt) * 2125307395;
				return value;
			case 10:
			{
				int num383 = value >>> 10;
				uint num384 = (uint)(value << 22);
				value = num383 | (int)num384;
				value -= -1035239660 + _secretKey[199];
				value ^= -755609206 ^ salt;
				return value;
			}
			case 11:
				value = ((value - -1177184477) ^ salt) - _secretKey[89];
				return value;
			case 12:
			{
				int num380 = (value - salt) ^ _secretKey[23];
				uint num381 = (uint)num380 >> 29;
				uint num382 = (uint)(num380 << 3);
				value = (int)(num381 | num382);
				return value;
			}
			case 13:
			{
				int num378 = value >>> 19;
				uint num379 = (uint)(value << 13);
				value = num378 | (int)num379;
				value = (value - _secretKey[68]) * 1170138479;
				value ^= -1510419150 ^ salt;
				return value;
			}
			case 14:
			{
				value ^= -1134639492 ^ salt;
				int num376 = value >>> 6;
				uint num377 = (uint)(value << 26);
				value = num376 | (int)num377;
				value = (value - _secretKey[156]) * 275824265;
				return value;
			}
			case 15:
			{
				int num373 = (value - salt) ^ _secretKey[95];
				uint num374 = (uint)num373 >> 7;
				uint num375 = (uint)(num373 << 25);
				value = (int)(num374 | num375);
				return value;
			}
			case 16:
			{
				int num371 = value >>> 6;
				uint num372 = (uint)(value << 26);
				value = num371 | (int)num372;
				value = (value - _secretKey[79]) * 1552472901;
				value ^= -759315565 ^ salt;
				return value;
			}
			case 17:
			{
				value ^= -3885258 ^ salt;
				int num369 = value >>> 2;
				uint num370 = (uint)(value << 30);
				value = num369 | (int)num370;
				value = (value - _secretKey[75]) * -1943909725;
				return value;
			}
			case 18:
			{
				int num367 = value >>> 9;
				uint num368 = (uint)(value << 23);
				value = num367 | (int)num368;
				value ^= 0x47FABA0B ^ salt;
				value = (value - _secretKey[153]) * 1985974175;
				return value;
			}
			case 19:
			{
				value ^= 0x2F40B213 ^ salt;
				int num365 = value >>> 11;
				uint num366 = (uint)(value << 21);
				value = num365 | (int)num366;
				value = (value - _secretKey[86]) * 1412922099;
				return value;
			}
			case 20:
				value = ((value - -512520382) ^ salt) - _secretKey[194];
				return value;
			case 21:
				value = ((value ^ -1864951858) - salt) ^ _secretKey[195];
				return value;
			case 22:
			{
				int num362 = (value - salt) ^ _secretKey[2];
				uint num363 = (uint)num362 >> 15;
				uint num364 = (uint)(num362 << 17);
				value = (int)(num363 | num364);
				return value;
			}
			case 23:
				value = (value - _secretKey[203] - salt) * 891162519;
				return value;
			case 24:
				value = ((value - 2026667919) ^ salt) - _secretKey[110];
				return value;
			case 25:
			{
				int num360 = value >>> 15;
				uint num361 = (uint)(value << 17);
				value = num360 | (int)num361;
				value ^= 0x176842D5 ^ salt;
				value -= 848657810 + _secretKey[133];
				return value;
			}
			case 26:
			{
				int num357 = (value - salt) ^ _secretKey[93];
				uint num358 = (uint)num357 >> 5;
				uint num359 = (uint)(num357 << 27);
				value = (int)(num358 | num359);
				return value;
			}
			case 27:
			{
				int num355 = value >>> 30;
				uint num356 = (uint)(value << 2);
				value = num355 | (int)num356;
				value -= 1284012732 + _secretKey[58];
				value ^= 0x4D2AFA9E ^ salt;
				return value;
			}
			case 28:
			{
				int num353 = value >>> 29;
				uint num354 = (uint)(value << 3);
				value = num353 | (int)num354;
				value = (value - _secretKey[138]) * -708470805;
				value ^= -1438081752 ^ salt;
				return value;
			}
			case 29:
			{
				int num350 = (value - salt) ^ _secretKey[240];
				uint num351 = (uint)num350 >> 6;
				uint num352 = (uint)(num350 << 26);
				value = (int)(num351 | num352);
				return value;
			}
			case 30:
			{
				value ^= 0x5F0B948D ^ salt;
				int num348 = value >>> 24;
				uint num349 = (uint)(value << 8);
				value = num348 | (int)num349;
				value = (value - _secretKey[215]) * 1857241631;
				return value;
			}
			case 31:
			{
				int num345 = (value - salt) ^ _secretKey[49];
				uint num346 = (uint)num345 >> 19;
				uint num347 = (uint)(num345 << 13);
				value = (int)(num346 | num347);
				return value;
			}
			case 32:
			{
				int num343 = value >>> 17;
				uint num344 = (uint)(value << 15);
				value = num343 | (int)num344;
				value -= -1038657413 + _secretKey[247];
				value ^= 0xD7B6F1F ^ salt;
				return value;
			}
			case 33:
			{
				int num341 = value >>> 23;
				uint num342 = (uint)(value << 9);
				value = num341 | (int)num342;
				value -= 459902223 + _secretKey[252];
				value ^= -484591087 ^ salt;
				return value;
			}
			case 34:
			{
				int num339 = value >>> 14;
				uint num340 = (uint)(value << 18);
				value = num339 | (int)num340;
				value ^= 0x46B64B6C ^ salt;
				value = (value - _secretKey[211]) * 1159592341;
				return value;
			}
			case 35:
			{
				int num337 = value >>> 15;
				uint num338 = (uint)(value << 17);
				value = num337 | (int)num338;
				value -= -283413931 + _secretKey[235];
				value ^= 0x62D53F1D ^ salt;
				return value;
			}
			case 36:
				value = ((value ^ -1892941953) - salt) ^ _secretKey[90];
				return value;
			case 37:
			{
				int num335 = value >>> 31;
				uint num336 = (uint)(value << 1);
				value = num335 | (int)num336;
				value = (value - _secretKey[111]) * -674216273;
				value ^= -1297440001 ^ salt;
				return value;
			}
			case 38:
			{
				value ^= 0x50A78FC6 ^ salt;
				int num333 = value >>> 31;
				uint num334 = (uint)(value << 1);
				value = num333 | (int)num334;
				value = (value - _secretKey[213]) * 803536783;
				return value;
			}
			case 39:
			{
				int num331 = value >>> 20;
				uint num332 = (uint)(value << 12);
				value = num331 | (int)num332;
				value -= 873171360 + _secretKey[72];
				value ^= -934836680 ^ salt;
				return value;
			}
			case 40:
			{
				int num329 = value >>> 18;
				uint num330 = (uint)(value << 14);
				value = num329 | (int)num330;
				value ^= -28088263 ^ salt;
				value = (value - _secretKey[140]) * 1881436791;
				return value;
			}
			case 41:
			{
				value ^= -312111197 ^ salt;
				int num327 = value >>> 1;
				uint num328 = (uint)(value << 31);
				value = num327 | (int)num328;
				value -= 969234286 + _secretKey[116];
				return value;
			}
			case 42:
				value = (value - _secretKey[29] - salt) * 2102789665;
				return value;
			case 43:
			{
				int num324 = (value - salt) ^ _secretKey[1];
				uint num325 = (uint)num324 >> 28;
				uint num326 = (uint)(num324 << 4);
				value = (int)(num325 | num326);
				return value;
			}
			case 44:
			{
				int num321 = (value - salt) ^ _secretKey[184];
				uint num322 = (uint)num321 >> 4;
				uint num323 = (uint)(num321 << 28);
				value = (int)(num322 | num323);
				return value;
			}
			case 45:
			{
				int num319 = value >>> 18;
				uint num320 = (uint)(value << 14);
				value = num319 | (int)num320;
				value ^= 0x3FA9575C ^ salt;
				value = (value - _secretKey[199]) * 85627791;
				return value;
			}
			case 46:
			{
				int num317 = value >>> 1;
				uint num318 = (uint)(value << 31);
				value = num317 | (int)num318;
				value = (value - _secretKey[200]) * 1138735395;
				value ^= 0xBB27987 ^ salt;
				return value;
			}
			case 47:
			{
				int num315 = value >>> 7;
				uint num316 = (uint)(value << 25);
				value = num315 | (int)num316;
				value ^= -1964107221 ^ salt;
				value = (value - _secretKey[10]) * -1413533649;
				return value;
			}
			case 48:
			{
				int num313 = value >>> 18;
				uint num314 = (uint)(value << 14);
				value = num313 | (int)num314;
				value ^= -38668552 ^ salt;
				value = (value - _secretKey[238]) * 665251331;
				return value;
			}
			case 49:
				value = (value - _secretKey[172] - salt) * -818173423;
				return value;
			case 50:
			{
				int num311 = value >>> 11;
				uint num312 = (uint)(value << 21);
				value = num311 | (int)num312;
				value ^= -2098495662 ^ salt;
				value -= 1412414820 + _secretKey[219];
				return value;
			}
			case 51:
			{
				int num308 = (value - salt) ^ _secretKey[97];
				uint num309 = (uint)num308 >> 10;
				uint num310 = (uint)(num308 << 22);
				value = (int)(num309 | num310);
				return value;
			}
			case 52:
			{
				value ^= -21948406 ^ salt;
				int num306 = value >>> 24;
				uint num307 = (uint)(value << 8);
				value = num306 | (int)num307;
				value = (value - _secretKey[63]) * -99761833;
				return value;
			}
			case 53:
			{
				int num303 = (value - salt) ^ _secretKey[221];
				uint num304 = (uint)num303 >> 7;
				uint num305 = (uint)(num303 << 25);
				value = (int)(num304 | num305);
				return value;
			}
			case 54:
				value = (value - _secretKey[96] - salt) * -2034360447;
				return value;
			case 55:
			{
				value ^= -1022882984 ^ salt;
				int num301 = value >>> 29;
				uint num302 = (uint)(value << 3);
				value = num301 | (int)num302;
				value = (value - _secretKey[29]) * -899658607;
				return value;
			}
			case 56:
			{
				int num299 = value >>> 12;
				uint num300 = (uint)(value << 20);
				value = num299 | (int)num300;
				value = (value - _secretKey[235]) * 340919493;
				value ^= 0x7E7C55EA ^ salt;
				return value;
			}
			case 57:
			{
				value ^= -720824840 ^ salt;
				int num297 = value >>> 21;
				uint num298 = (uint)(value << 11);
				value = num297 | (int)num298;
				value -= -503448718 + _secretKey[175];
				return value;
			}
			case 58:
				value = (value - _secretKey[231] - salt) * 913639057;
				return value;
			case 59:
			{
				int num294 = (value - salt) ^ _secretKey[75];
				uint num295 = (uint)num294 >> 19;
				uint num296 = (uint)(num294 << 13);
				value = (int)(num295 | num296);
				return value;
			}
			case 60:
			{
				value ^= 0x54AED587 ^ salt;
				int num292 = value >>> 27;
				uint num293 = (uint)(value << 5);
				value = num292 | (int)num293;
				value = (value - _secretKey[171]) * 238093953;
				return value;
			}
			case 61:
			{
				int num290 = value >>> 15;
				uint num291 = (uint)(value << 17);
				value = num290 | (int)num291;
				value = (value - _secretKey[84]) * -2096065051;
				value ^= 0x516F5E53 ^ salt;
				return value;
			}
			case 62:
			{
				int num288 = value >>> 6;
				uint num289 = (uint)(value << 26);
				value = num288 | (int)num289;
				value ^= -1974823163 ^ salt;
				value = (value - _secretKey[132]) * 303900345;
				return value;
			}
			case 63:
			{
				int num285 = (value - salt) ^ _secretKey[119];
				uint num286 = (uint)num285 >> 22;
				uint num287 = (uint)(num285 << 10);
				value = (int)(num286 | num287);
				return value;
			}
			case 64:
				value = ((value ^ 0x4B3DE3D0) - salt) ^ _secretKey[15];
				return value;
			case 65:
				value = ((value - 1780280992) ^ salt) - _secretKey[126];
				return value;
			case 66:
			{
				int num283 = value >>> 13;
				uint num284 = (uint)(value << 19);
				value = num283 | (int)num284;
				value ^= -1198162446 ^ salt;
				value = (value - _secretKey[85]) * 1314512283;
				return value;
			}
			case 67:
				value = (value - _secretKey[128] - salt) * 463417823;
				return value;
			case 68:
			{
				int num280 = (value - salt) ^ _secretKey[178];
				uint num281 = (uint)num280 >> 24;
				uint num282 = (uint)(num280 << 8);
				value = (int)(num281 | num282);
				return value;
			}
			case 69:
				value = ((value ^ 0x6250426C) - salt) ^ _secretKey[61];
				return value;
			case 70:
			{
				value ^= 0x329D5699 ^ salt;
				int num278 = value >>> 17;
				uint num279 = (uint)(value << 15);
				value = num278 | (int)num279;
				value = (value - _secretKey[83]) * 368180765;
				return value;
			}
			case 71:
			{
				int num275 = (value - salt) ^ _secretKey[169];
				uint num276 = (uint)num275 >> 16;
				uint num277 = (uint)(num275 << 16);
				value = (int)(num276 | num277);
				return value;
			}
			case 72:
			{
				int num273 = value >>> 20;
				uint num274 = (uint)(value << 12);
				value = num273 | (int)num274;
				value -= -2092062916 + _secretKey[138];
				value ^= 0x3FACC4C4 ^ salt;
				return value;
			}
			case 73:
				value = (value - _secretKey[34] - salt) * -495145181;
				return value;
			case 74:
			{
				value ^= -145743337 ^ salt;
				int num271 = value >>> 29;
				uint num272 = (uint)(value << 3);
				value = num271 | (int)num272;
				value = (value - _secretKey[30]) * 1735064809;
				return value;
			}
			case 75:
			{
				value ^= 0x10BED2D3 ^ salt;
				int num269 = value >>> 4;
				uint num270 = (uint)(value << 28);
				value = num269 | (int)num270;
				value = (value - _secretKey[142]) * 442035963;
				return value;
			}
			case 76:
				value = (value - _secretKey[156] - salt) * -971441783;
				return value;
			case 77:
			{
				value ^= 0x3150155F ^ salt;
				int num267 = value >>> 7;
				uint num268 = (uint)(value << 25);
				value = num267 | (int)num268;
				value -= 314625916 + _secretKey[192];
				return value;
			}
			case 78:
				value = (value - _secretKey[141] - salt) * -1649657957;
				return value;
			case 79:
			{
				int num265 = value >>> 11;
				uint num266 = (uint)(value << 21);
				value = num265 | (int)num266;
				value ^= -11549173 ^ salt;
				value -= 1607953190 + _secretKey[133];
				return value;
			}
			case 80:
			{
				int num263 = value >>> 25;
				uint num264 = (uint)(value << 7);
				value = num263 | (int)num264;
				value -= 687186546 + _secretKey[95];
				value ^= -1454482890 ^ salt;
				return value;
			}
			case 81:
				value = ((value ^ 0x3091C9A9) - salt) ^ _secretKey[195];
				return value;
			case 82:
			{
				value ^= 0xCB6DB26 ^ salt;
				int num261 = value >>> 19;
				uint num262 = (uint)(value << 13);
				value = num261 | (int)num262;
				value -= 1998643542 + _secretKey[171];
				return value;
			}
			case 83:
			{
				value ^= -696314173 ^ salt;
				int num259 = value >>> 14;
				uint num260 = (uint)(value << 18);
				value = num259 | (int)num260;
				value -= 542686146 + _secretKey[249];
				return value;
			}
			case 84:
			{
				value ^= 0x7137F27 ^ salt;
				int num257 = value >>> 9;
				uint num258 = (uint)(value << 23);
				value = num257 | (int)num258;
				value -= 1734820207 + _secretKey[2];
				return value;
			}
			case 85:
				value = ((value ^ 0x5C9BBC9A) - salt) ^ _secretKey[143];
				return value;
			case 86:
			{
				value ^= -1402843691 ^ salt;
				int num255 = value >>> 5;
				uint num256 = (uint)(value << 27);
				value = num255 | (int)num256;
				value -= -217984331 + _secretKey[146];
				return value;
			}
			case 87:
				value = (value - _secretKey[5] - salt) * -814971689;
				return value;
			case 88:
			{
				value ^= -2044505542 ^ salt;
				int num253 = value >>> 28;
				uint num254 = (uint)(value << 4);
				value = num253 | (int)num254;
				value = (value - _secretKey[158]) * 681320217;
				return value;
			}
			case 89:
				value = ((value - -1213654475) ^ salt) - _secretKey[40];
				return value;
			case 90:
			{
				int num251 = value >>> 6;
				uint num252 = (uint)(value << 26);
				value = num251 | (int)num252;
				value = (value - _secretKey[206]) * 583163349;
				value ^= -1886972278 ^ salt;
				return value;
			}
			case 91:
			{
				value ^= -979249928 ^ salt;
				int num249 = value >>> 23;
				uint num250 = (uint)(value << 9);
				value = num249 | (int)num250;
				value -= -1724625239 + _secretKey[223];
				return value;
			}
			case 92:
				value = ((value ^ -1104541704) - salt) ^ _secretKey[83];
				return value;
			case 93:
				value = ((value ^ 0x128BC648) - salt) ^ _secretKey[31];
				return value;
			case 94:
			{
				int num247 = value >>> 17;
				uint num248 = (uint)(value << 15);
				value = num247 | (int)num248;
				value = (value - _secretKey[176]) * 1535026385;
				value ^= 0x6F198F7 ^ salt;
				return value;
			}
			case 95:
			{
				value ^= 0x7F29AEBD ^ salt;
				int num245 = value >>> 2;
				uint num246 = (uint)(value << 30);
				value = num245 | (int)num246;
				value = (value - _secretKey[87]) * 1779203413;
				return value;
			}
			case 96:
			{
				value ^= 0xD71641D ^ salt;
				int num243 = value >>> 16;
				uint num244 = (uint)(value << 16);
				value = num243 | (int)num244;
				value = (value - _secretKey[174]) * 521638757;
				return value;
			}
			case 97:
			{
				value ^= -1703839105 ^ salt;
				int num241 = value >>> 1;
				uint num242 = (uint)(value << 31);
				value = num241 | (int)num242;
				value = (value - _secretKey[175]) * -1131776573;
				return value;
			}
			case 98:
			{
				int num239 = value >>> 15;
				uint num240 = (uint)(value << 17);
				value = num239 | (int)num240;
				value -= -1783079937 + _secretKey[78];
				value ^= -447564571 ^ salt;
				return value;
			}
			case 99:
				value = ((value ^ -316631669) - salt) ^ _secretKey[111];
				return value;
			case 100:
			{
				int num237 = value >>> 24;
				uint num238 = (uint)(value << 8);
				value = num237 | (int)num238;
				value = (value - _secretKey[252]) * 898292471;
				value ^= -405694625 ^ salt;
				return value;
			}
			case 101:
			{
				int num235 = value >>> 6;
				uint num236 = (uint)(value << 26);
				value = num235 | (int)num236;
				value ^= -1551058348 ^ salt;
				value = (value - _secretKey[212]) * -22167815;
				return value;
			}
			case 102:
				value = ((value - -853736135) ^ salt) - _secretKey[18];
				return value;
			case 103:
				value = ((value - 1321376878) ^ salt) - _secretKey[116];
				return value;
			case 104:
			{
				value ^= 0x2049A51D ^ salt;
				int num233 = value;
				uint num234 = (uint)value;
				value = num233 | (int)num234;
				value = (value - _secretKey[7]) * -1964889845;
				return value;
			}
			case 105:
			{
				value ^= 0x4621A084 ^ salt;
				int num231 = value >>> 4;
				uint num232 = (uint)(value << 28);
				value = num231 | (int)num232;
				value -= -822594180 + _secretKey[1];
				return value;
			}
			case 106:
				value = ((value - -882893600) ^ salt) - _secretKey[110];
				return value;
			case 107:
			{
				value ^= -1566546809 ^ salt;
				int num229 = value >>> 23;
				uint num230 = (uint)(value << 9);
				value = num229 | (int)num230;
				value = (value - _secretKey[114]) * 406480373;
				return value;
			}
			case 108:
				value = (value - _secretKey[97] - salt) * 200608377;
				return value;
			case 109:
			{
				int num227 = value >>> 7;
				uint num228 = (uint)(value << 25);
				value = num227 | (int)num228;
				value -= 1161425930 + _secretKey[43];
				value ^= -72794161 ^ salt;
				return value;
			}
			case 110:
				value = ((value - -1619543125) ^ salt) - _secretKey[238];
				return value;
			case 111:
			{
				int num225 = value >>> 12;
				uint num226 = (uint)(value << 20);
				value = num225 | (int)num226;
				value -= -1766468683 + _secretKey[241];
				value ^= 0x45C3C9F2 ^ salt;
				return value;
			}
			case 112:
			{
				int num223 = value >>> 11;
				uint num224 = (uint)(value << 21);
				value = num223 | (int)num224;
				value ^= 0x1340E252 ^ salt;
				value -= 251687012 + _secretKey[219];
				return value;
			}
			case 113:
				value = ((value - -1049972438) ^ salt) - _secretKey[97];
				return value;
			case 114:
			{
				int num221 = value >>> 10;
				uint num222 = (uint)(value << 22);
				value = num221 | (int)num222;
				value = (value - _secretKey[216]) * 594045631;
				value ^= -492239002 ^ salt;
				return value;
			}
			case 115:
				value = ((value - -748126329) ^ salt) - _secretKey[221];
				return value;
			case 116:
			{
				int num219 = value >>> 17;
				uint num220 = (uint)(value << 15);
				value = num219 | (int)num220;
				value ^= -5933889 ^ salt;
				value -= -441051263 + _secretKey[96];
				return value;
			}
			case 117:
			{
				value ^= 0x206B2EEA ^ salt;
				int num217 = value >>> 11;
				uint num218 = (uint)(value << 21);
				value = num217 | (int)num218;
				value = (value - _secretKey[88]) * 1253478165;
				return value;
			}
			case 118:
				value = (value - _secretKey[140] - salt) * 1897067971;
				return value;
			case 119:
			{
				int num214 = (value - salt) ^ _secretKey[175];
				uint num215 = (uint)num214 >> 18;
				uint num216 = (uint)(num214 << 14);
				value = (int)(num215 | num216);
				return value;
			}
			case 120:
			{
				value ^= 0x4D84BCE7 ^ salt;
				int num212 = value >>> 16;
				uint num213 = (uint)(value << 16);
				value = num212 | (int)num213;
				value = (value - _secretKey[57]) * -927555255;
				return value;
			}
			case 121:
			{
				int num210 = value >>> 1;
				uint num211 = (uint)(value << 31);
				value = num210 | (int)num211;
				value -= 678597707 + _secretKey[119];
				value ^= -547380749 ^ salt;
				return value;
			}
			case 122:
			{
				int num208 = value >>> 19;
				uint num209 = (uint)(value << 13);
				value = num208 | (int)num209;
				value = (value - _secretKey[191]) * -1394333385;
				value ^= 0x28BEEFBB ^ salt;
				return value;
			}
			case 123:
			{
				int num205 = (value - salt) ^ _secretKey[15];
				uint num206 = (uint)num205 >> 20;
				uint num207 = (uint)(num205 << 12);
				value = (int)(num206 | num207);
				return value;
			}
			case 124:
			{
				int num202 = (value - salt) ^ _secretKey[132];
				uint num203 = (uint)num202 >> 8;
				uint num204 = (uint)(num202 << 24);
				value = (int)(num203 | num204);
				return value;
			}
			case 125:
				value = (value - _secretKey[120] - salt) * 412809175;
				return value;
			case 126:
				value = ((value - -1374139785) ^ salt) - _secretKey[197];
				return value;
			case 127:
			{
				int num199 = (value - salt) ^ _secretKey[26];
				uint num200 = (uint)num199 >> 15;
				uint num201 = (uint)(num199 << 17);
				value = (int)(num200 | num201);
				return value;
			}
			case 128:
			{
				int num197 = value >>> 21;
				uint num198 = (uint)(value << 11);
				value = num197 | (int)num198;
				value -= 723646816 + _secretKey[146];
				value ^= 0x545B777E ^ salt;
				return value;
			}
			case 129:
			{
				value ^= 0x7F187A80 ^ salt;
				int num195 = value >>> 30;
				uint num196 = (uint)(value << 2);
				value = num195 | (int)num196;
				value -= 1410706317 + _secretKey[165];
				return value;
			}
			case 130:
			{
				int num193 = value >>> 12;
				uint num194 = (uint)(value << 20);
				value = num193 | (int)num194;
				value -= -483221582 + _secretKey[93];
				value ^= 0x4B65EFD8 ^ salt;
				return value;
			}
			case 131:
			{
				int num191 = value >>> 17;
				uint num192 = (uint)(value << 15);
				value = num191 | (int)num192;
				value ^= 0x5B4D8553 ^ salt;
				value -= -1872731835 + _secretKey[53];
				return value;
			}
			case 132:
			{
				int num189 = value >>> 10;
				uint num190 = (uint)(value << 22);
				value = num189 | (int)num190;
				value ^= 0x12475CA9 ^ salt;
				value -= 264114638 + _secretKey[240];
				return value;
			}
			case 133:
			{
				value ^= -1266414649 ^ salt;
				int num187 = value >>> 20;
				uint num188 = (uint)(value << 12);
				value = num187 | (int)num188;
				value -= 824712252 + _secretKey[138];
				return value;
			}
			case 134:
			{
				value ^= 0x7F2E3F1E ^ salt;
				int num185 = value >>> 25;
				uint num186 = (uint)(value << 7);
				value = num185 | (int)num186;
				value -= -766337246 + _secretKey[35];
				return value;
			}
			case 135:
			{
				int num183 = value >>> 14;
				uint num184 = (uint)(value << 18);
				value = num183 | (int)num184;
				value ^= 0x64590332 ^ salt;
				value -= -1997614825 + _secretKey[165];
				return value;
			}
			case 136:
			{
				int num181 = value >>> 28;
				uint num182 = (uint)(value << 4);
				value = num181 | (int)num182;
				value ^= -1305042504 ^ salt;
				value = (value - _secretKey[57]) * 949096539;
				return value;
			}
			case 137:
			{
				int num178 = (value - salt) ^ _secretKey[192];
				uint num179 = (uint)num178 >> 28;
				uint num180 = (uint)(num178 << 4);
				value = (int)(num179 | num180);
				return value;
			}
			case 138:
				value = ((value ^ 0x663C3A5F) - salt) ^ _secretKey[135];
				return value;
			case 139:
				value = (value - _secretKey[79] - salt) * -307106491;
				return value;
			case 140:
			{
				value ^= 0x300F77A2 ^ salt;
				int num176 = value >>> 11;
				uint num177 = (uint)(value << 21);
				value = num176 | (int)num177;
				value -= -408450171 + _secretKey[11];
				return value;
			}
			case 141:
				value = ((value - -433941646) ^ salt) - _secretKey[95];
				return value;
			case 142:
			{
				int num174 = value >>> 26;
				uint num175 = (uint)(value << 6);
				value = num174 | (int)num175;
				value ^= 0x7F1AEFC3 ^ salt;
				value -= 1775820811 + _secretKey[169];
				return value;
			}
			case 143:
			{
				int num172 = value >>> 2;
				uint num173 = (uint)(value << 30);
				value = num172 | (int)num173;
				value ^= 0x6CF7226 ^ salt;
				value = (value - _secretKey[19]) * 1566112771;
				return value;
			}
			case 144:
			{
				value ^= -1181275232 ^ salt;
				int num170 = value >>> 3;
				uint num171 = (uint)(value << 29);
				value = num170 | (int)num171;
				value -= -650723591 + _secretKey[206];
				return value;
			}
			case 145:
				value = (value - _secretKey[169] - salt) * 39803307;
				return value;
			case 146:
				value = ((value ^ -1297404981) - salt) ^ _secretKey[154];
				return value;
			case 147:
			{
				value ^= 0x2FC92085 ^ salt;
				int num168 = value >>> 18;
				uint num169 = (uint)(value << 14);
				value = num168 | (int)num169;
				value = (value - _secretKey[181]) * -1217833329;
				return value;
			}
			case 148:
			{
				int num166 = value >>> 29;
				uint num167 = (uint)(value << 3);
				value = num166 | (int)num167;
				value ^= 0x5D662B05 ^ salt;
				value -= -1933121809 + _secretKey[230];
				return value;
			}
			case 149:
			{
				int num163 = (value - salt) ^ _secretKey[188];
				uint num164 = (uint)num163 >> 30;
				uint num165 = (uint)(num163 << 2);
				value = (int)(num164 | num165);
				return value;
			}
			case 150:
			{
				int num160 = (value - salt) ^ _secretKey[53];
				uint num161 = (uint)num160 >> 30;
				uint num162 = (uint)(num160 << 2);
				value = (int)(num161 | num162);
				return value;
			}
			case 151:
				value = ((value - -2119615805) ^ salt) - _secretKey[138];
				return value;
			case 152:
			{
				value ^= 0xD30A7A9 ^ salt;
				int num158 = value >>> 16;
				uint num159 = (uint)(value << 16);
				value = num158 | (int)num159;
				value = (value - _secretKey[102]) * -1630338257;
				return value;
			}
			case 153:
			{
				value ^= 0x589D6CF8 ^ salt;
				int num156 = value >>> 13;
				uint num157 = (uint)(value << 19);
				value = num156 | (int)num157;
				value = (value - _secretKey[248]) * -1360595481;
				return value;
			}
			case 154:
				value = (value - _secretKey[72] - salt) * 1812161233;
				return value;
			case 155:
			{
				value ^= -81016400 ^ salt;
				int num154 = value >>> 17;
				uint num155 = (uint)(value << 15);
				value = num154 | (int)num155;
				value = (value - _secretKey[247]) * -47344461;
				return value;
			}
			case 156:
			{
				value ^= -1187848798 ^ salt;
				int num152 = value >>> 23;
				uint num153 = (uint)(value << 9);
				value = num152 | (int)num153;
				value = (value - _secretKey[252]) * -1858496529;
				return value;
			}
			case 157:
			{
				int num150 = value >>> 16;
				uint num151 = (uint)(value << 16);
				value = num150 | (int)num151;
				value ^= 0x46AFA5AE ^ salt;
				value -= 605454035 + _secretKey[108];
				return value;
			}
			case 158:
			{
				int num148 = value >>> 1;
				uint num149 = (uint)(value << 31);
				value = num148 | (int)num149;
				value ^= -451761745 ^ salt;
				value -= 2112611413 + _secretKey[235];
				return value;
			}
			case 159:
				value = ((value ^ 0x62FC395A) - salt) ^ _secretKey[229];
				return value;
			case 160:
			{
				value ^= -431219573 ^ salt;
				int num146 = value >>> 31;
				uint num147 = (uint)(value << 1);
				value = num146 | (int)num147;
				value = (value - _secretKey[111]) * 1706905775;
				return value;
			}
			case 161:
			{
				int num144 = value >>> 28;
				uint num145 = (uint)(value << 4);
				value = num144 | (int)num145;
				value = (value - _secretKey[198]) * -580820577;
				value ^= 0x62E151D5 ^ salt;
				return value;
			}
			case 162:
			{
				value ^= 0x2451BB54 ^ salt;
				int num142 = value >>> 20;
				uint num143 = (uint)(value << 12);
				value = num142 | (int)num143;
				value -= -1278798944 + _secretKey[72];
				return value;
			}
			case 163:
			{
				int num140 = value >>> 26;
				uint num141 = (uint)(value << 6);
				value = num140 | (int)num141;
				value ^= -1055021038 ^ salt;
				value = (value - _secretKey[57]) * -620746171;
				return value;
			}
			case 164:
			{
				int num138 = value >>> 7;
				uint num139 = (uint)(value << 25);
				value = num138 | (int)num139;
				value ^= 0x52CF29A3 ^ salt;
				value = (value - _secretKey[225]) * 2035776477;
				return value;
			}
			case 165:
			{
				int num136 = value >>> 1;
				uint num137 = (uint)(value << 31);
				value = num136 | (int)num137;
				value -= -1939584600 + _secretKey[124];
				value ^= 0x12F4F61D ^ salt;
				return value;
			}
			case 166:
			{
				int num134 = value >>> 14;
				uint num135 = (uint)(value << 18);
				value = num134 | (int)num135;
				value ^= 0x7A0BC1E0 ^ salt;
				value = (value - _secretKey[184]) * -748679859;
				return value;
			}
			case 167:
				value = ((value ^ -312123044) - salt) ^ _secretKey[114];
				return value;
			case 168:
			{
				int num132 = value >>> 1;
				uint num133 = (uint)(value << 31);
				value = num132 | (int)num133;
				value ^= -1299860280 ^ salt;
				value -= 1897551751 + _secretKey[139];
				return value;
			}
			case 169:
			{
				int num129 = (value - salt) ^ _secretKey[10];
				uint num130 = (uint)num129 >> 15;
				uint num131 = (uint)(num129 << 17);
				value = (int)(num130 | num131);
				return value;
			}
			case 170:
				value = (value - _secretKey[60] - salt) * 609589815;
				return value;
			case 171:
			{
				int num127 = value >>> 21;
				uint num128 = (uint)(value << 11);
				value = num127 | (int)num128;
				value = (value - _secretKey[242]) * 893240649;
				value ^= 0x30EEC0EE ^ salt;
				return value;
			}
			case 172:
				value = ((value ^ 0x36E71DAC) - salt) ^ _secretKey[89];
				return value;
			case 173:
				value = ((value - -1261901861) ^ salt) - _secretKey[82];
				return value;
			case 174:
			{
				value ^= -1758870671 ^ salt;
				int num125 = value >>> 1;
				uint num126 = (uint)(value << 31);
				value = num125 | (int)num126;
				value = (value - _secretKey[42]) * -1163763527;
				return value;
			}
			case 175:
			{
				int num123 = value >>> 14;
				uint num124 = (uint)(value << 18);
				value = num123 | (int)num124;
				value -= 1254595032 + _secretKey[10];
				value ^= -99371457 ^ salt;
				return value;
			}
			case 176:
			{
				int num121 = value;
				uint num122 = (uint)value;
				value = num121 | (int)num122;
				value ^= -2036462975 ^ salt;
				value -= 1901168605 + _secretKey[131];
				return value;
			}
			case 177:
			{
				value ^= -805817000 ^ salt;
				int num119 = value >>> 29;
				uint num120 = (uint)(value << 3);
				value = num119 | (int)num120;
				value = (value - _secretKey[29]) * -1809334639;
				return value;
			}
			case 178:
			{
				int num117 = value >>> 12;
				uint num118 = (uint)(value << 20);
				value = num117 | (int)num118;
				value ^= 0x2D7405EB ^ salt;
				value -= 28490730 + _secretKey[13];
				return value;
			}
			case 179:
			{
				int num115 = value >>> 24;
				uint num116 = (uint)(value << 8);
				value = num115 | (int)num116;
				value -= -41308497 + _secretKey[85];
				value ^= 0x6C013972 ^ salt;
				return value;
			}
			case 180:
				value = ((value ^ 0x5D337070) - salt) ^ _secretKey[231];
				return value;
			case 181:
			{
				value ^= -1148350591 ^ salt;
				int num113 = value >>> 23;
				uint num114 = (uint)(value << 9);
				value = num113 | (int)num114;
				value -= -542613261 + _secretKey[75];
				return value;
			}
			case 182:
			{
				int num111 = value >>> 19;
				uint num112 = (uint)(value << 13);
				value = num111 | (int)num112;
				value ^= 0x6DD636BF ^ salt;
				value -= 1462569147 + _secretKey[135];
				return value;
			}
			case 183:
			{
				int num109 = value >>> 8;
				uint num110 = (uint)(value << 24);
				value = num109 | (int)num110;
				value ^= -159244912 ^ salt;
				value = (value - _secretKey[15]) * -663204867;
				return value;
			}
			case 184:
			{
				int num106 = (value - salt) ^ _secretKey[230];
				uint num107 = (uint)num106 >> 5;
				uint num108 = (uint)(num106 << 27);
				value = (int)(num107 | num108);
				return value;
			}
			case 185:
			{
				value ^= 0x489FBDD0 ^ salt;
				int num104 = value >>> 5;
				uint num105 = (uint)(value << 27);
				value = num104 | (int)num105;
				value -= 45305078 + _secretKey[119];
				return value;
			}
			case 186:
			{
				int num102 = value;
				uint num103 = (uint)value;
				value = num102 | (int)num103;
				value ^= 0x21CD427E ^ salt;
				value -= 148564506 + _secretKey[160];
				return value;
			}
			case 187:
			{
				int num99 = (value - salt) ^ _secretKey[242];
				uint num100 = (uint)num99 >> 21;
				uint num101 = (uint)(num99 << 11);
				value = (int)(num100 | num101);
				return value;
			}
			case 188:
			{
				value ^= 0x2B878960 ^ salt;
				int num97 = value;
				uint num98 = (uint)value;
				value = num97 | (int)num98;
				value = (value - _secretKey[30]) * -1488719571;
				return value;
			}
			case 189:
			{
				int num94 = (value - salt) ^ _secretKey[93];
				uint num95 = (uint)num94 >> 18;
				uint num96 = (uint)(num94 << 14);
				value = (int)(num95 | num96);
				return value;
			}
			case 190:
			{
				int num91 = (value - salt) ^ _secretKey[69];
				uint num92 = (uint)num91 >> 29;
				uint num93 = (uint)(num91 << 3);
				value = (int)(num92 | num93);
				return value;
			}
			case 191:
			{
				int num89 = value >>> 14;
				uint num90 = (uint)(value << 18);
				value = num89 | (int)num90;
				value = (value - _secretKey[153]) * 1590990225;
				value ^= 0x57DD0C53 ^ salt;
				return value;
			}
			case 192:
				value = ((value - 1345231273) ^ salt) - _secretKey[170];
				return value;
			case 193:
			{
				int num86 = (value - salt) ^ _secretKey[138];
				uint num87 = (uint)num86 >> 28;
				uint num88 = (uint)(num86 << 4);
				value = (int)(num87 | num88);
				return value;
			}
			case 194:
			{
				value ^= -1086752221 ^ salt;
				int num84 = value >>> 2;
				uint num85 = (uint)(value << 30);
				value = num84 | (int)num85;
				value -= -1649692985 + _secretKey[138];
				return value;
			}
			case 195:
			{
				int num82 = value >>> 5;
				uint num83 = (uint)(value << 27);
				value = num82 | (int)num83;
				value = (value - _secretKey[23]) * -718602987;
				value ^= 0xCE5661E ^ salt;
				return value;
			}
			case 196:
			{
				int num80 = value >>> 25;
				uint num81 = (uint)(value << 7);
				value = num80 | (int)num81;
				value -= -922639548 + _secretKey[211];
				value ^= 0x677B2A8E ^ salt;
				return value;
			}
			case 197:
			{
				int num78 = value;
				uint num79 = (uint)value;
				value = num78 | (int)num79;
				value -= -1729078426 + _secretKey[124];
				value ^= -1590872932 ^ salt;
				return value;
			}
			case 198:
			{
				int num76 = value >>> 13;
				uint num77 = (uint)(value << 19);
				value = num76 | (int)num77;
				value ^= 0x7D3FBC93 ^ salt;
				value -= -2086916257 + _secretKey[135];
				return value;
			}
			case 199:
				value = ((value ^ -1188487898) - salt) ^ _secretKey[133];
				return value;
			case 200:
				value = (value - _secretKey[162] - salt) * -1592735389;
				return value;
			case 201:
			{
				int num74 = value >>> 11;
				uint num75 = (uint)(value << 21);
				value = num74 | (int)num75;
				value -= -1882888353 + _secretKey[153];
				value ^= 0x7C6F8472 ^ salt;
				return value;
			}
			case 202:
			{
				value ^= -1855365205 ^ salt;
				int num72 = value >>> 22;
				uint num73 = (uint)(value << 10);
				value = num72 | (int)num73;
				value = (value - _secretKey[58]) * -1429384213;
				return value;
			}
			case 203:
				value = (value - _secretKey[66] - salt) * 180652695;
				return value;
			case 204:
			{
				int num70 = value;
				uint num71 = (uint)value;
				value = num70 | (int)num71;
				value ^= 0x637AC0C3 ^ salt;
				value = (value - _secretKey[206]) * 715760713;
				return value;
			}
			case 205:
				value = (value - _secretKey[169] - salt) * -19415893;
				return value;
			case 206:
			{
				int num68 = value >>> 14;
				uint num69 = (uint)(value << 18);
				value = num68 | (int)num69;
				value = (value - _secretKey[143]) * 408562579;
				value ^= -387621173 ^ salt;
				return value;
			}
			case 207:
				value = ((value ^ -1302837102) - salt) ^ _secretKey[133];
				return value;
			case 208:
			{
				int num66 = value >>> 29;
				uint num67 = (uint)(value << 3);
				value = num66 | (int)num67;
				value = (value - _secretKey[5]) * 199587543;
				value ^= 0x47A2F1EF ^ salt;
				return value;
			}
			case 209:
				value = ((value - -1698116194) ^ salt) - _secretKey[188];
				return value;
			case 210:
			{
				int num64 = value >>> 3;
				uint num65 = (uint)(value << 29);
				value = num64 | (int)num65;
				value -= -5412811 + _secretKey[40];
				value ^= 0x38F8C67E ^ salt;
				return value;
			}
			case 211:
			{
				int num62 = value >>> 16;
				uint num63 = (uint)(value << 16);
				value = num62 | (int)num63;
				value ^= -261186202 ^ salt;
				value = (value - _secretKey[206]) * 250403797;
				return value;
			}
			case 212:
				value = ((value ^ 0x56803EDF) - salt) ^ _secretKey[215];
				return value;
			case 213:
				value = ((value - -48271475) ^ salt) - _secretKey[248];
				return value;
			case 214:
			{
				value ^= 0x10BB357B ^ salt;
				int num60 = value >>> 31;
				uint num61 = (uint)(value << 1);
				value = num60 | (int)num61;
				value = (value - _secretKey[72]) * -1743417391;
				return value;
			}
			case 215:
			{
				value ^= -1507466225 ^ salt;
				int num58 = value >>> 17;
				uint num59 = (uint)(value << 15);
				value = num58 | (int)num59;
				value = (value - _secretKey[176]) * -795921711;
				return value;
			}
			case 216:
			{
				int num55 = (value - salt) ^ _secretKey[162];
				uint num56 = (uint)num55 >> 23;
				uint num57 = (uint)(num55 << 9);
				value = (int)(num56 | num57);
				return value;
			}
			case 217:
				value = ((value ^ -1329546797) - salt) ^ _secretKey[108];
				return value;
			case 218:
			{
				int num53 = value >>> 11;
				uint num54 = (uint)(value << 21);
				value = num53 | (int)num54;
				value -= 1710889501 + _secretKey[85];
				value ^= 0x32746930 ^ salt;
				return value;
			}
			case 219:
				value = ((value ^ -339712479) - salt) ^ _secretKey[127];
				return value;
			case 220:
			{
				int num51 = value >>> 15;
				uint num52 = (uint)(value << 17);
				value = num51 | (int)num52;
				value -= -308188673 + _secretKey[78];
				value ^= -1008587035 ^ salt;
				return value;
			}
			case 221:
				value = (value - _secretKey[111] - salt) * 773277731;
				return value;
			case 222:
				value = (value - _secretKey[198] - salt) * 1149219487;
				return value;
			case 223:
				value = ((value - -449129672) ^ salt) - _secretKey[160];
				return value;
			case 224:
			{
				int num49 = value >>> 12;
				uint num50 = (uint)(value << 20);
				value = num49 | (int)num50;
				value ^= -180027834 ^ salt;
				value = (value - _secretKey[84]) * 102372989;
				return value;
			}
			case 225:
				value = ((value ^ 0x38631B12) - salt) ^ _secretKey[58];
				return value;
			case 226:
			{
				value ^= 0x50865707 ^ salt;
				int num47 = value >>> 3;
				uint num48 = (uint)(value << 29);
				value = num47 | (int)num48;
				value -= 694016884 + _secretKey[225];
				return value;
			}
			case 227:
			{
				value ^= 0x6426A001 ^ salt;
				int num45 = value >>> 28;
				uint num46 = (uint)(value << 4);
				value = num45 | (int)num46;
				value -= -870643939 + _secretKey[168];
				return value;
			}
			case 228:
			{
				int num42 = (value - salt) ^ _secretKey[184];
				uint num43 = (uint)num42 >> 4;
				uint num44 = (uint)(num42 << 28);
				value = (int)(num43 | num44);
				return value;
			}
			case 229:
			{
				value ^= -1727043214 ^ salt;
				int num40 = value >>> 28;
				uint num41 = (uint)(value << 4);
				value = num40 | (int)num41;
				value -= 1785715822 + _secretKey[199];
				return value;
			}
			case 230:
				value = ((value ^ -1277148537) - salt) ^ _secretKey[139];
				return value;
			case 231:
			{
				int num38 = value >>> 10;
				uint num39 = (uint)(value << 22);
				value = num38 | (int)num39;
				value ^= 0x73AF61CF ^ salt;
				value = (value - _secretKey[226]) * -528829791;
				return value;
			}
			case 232:
			{
				int num36 = value >>> 14;
				uint num37 = (uint)(value << 18);
				value = num36 | (int)num37;
				value = (value - _secretKey[171]) * 1486956053;
				value ^= -879839609 ^ salt;
				return value;
			}
			case 233:
				value = ((value - 328489970) ^ salt) - _secretKey[181];
				return value;
			case 234:
				value = (value - _secretKey[89] - salt) * -1387476699;
				return value;
			case 235:
			{
				int num34 = value >>> 8;
				uint num35 = (uint)(value << 24);
				value = num34 | (int)num35;
				value -= -1977097134 + _secretKey[203];
				value ^= 0x4CE3D6DB ^ salt;
				return value;
			}
			case 236:
				value = ((value - 1890859361) ^ salt) - _secretKey[113];
				return value;
			case 237:
			{
				value ^= 0x557F69CE ^ salt;
				int num32 = value >>> 10;
				uint num33 = (uint)(value << 22);
				value = num32 | (int)num33;
				value -= 1045620543 + _secretKey[216];
				return value;
			}
			case 238:
			{
				int num30 = value;
				uint num31 = (uint)value;
				value = num30 | (int)num31;
				value ^= 0x5EDA0181 ^ salt;
				value -= -1706485027 + _secretKey[131];
				return value;
			}
			case 239:
			{
				int num28 = value >>> 24;
				uint num29 = (uint)(value << 8);
				value = num28 | (int)num29;
				value ^= 0x429E4A3D ^ salt;
				value -= 1271081841 + _secretKey[29];
				return value;
			}
			case 240:
			{
				int num26 = value >>> 12;
				uint num27 = (uint)(value << 20);
				value = num26 | (int)num27;
				value = (value - _secretKey[235]) * 1588287429;
				value ^= -842525462 ^ salt;
				return value;
			}
			case 241:
				value = ((value - 1030822002) ^ salt) - _secretKey[175];
				return value;
			case 242:
			{
				value ^= 0x3064F2E7 ^ salt;
				int num24 = value >>> 16;
				uint num25 = (uint)(value << 16);
				value = num24 | (int)num25;
				value = (value - _secretKey[57]) * 769862473;
				return value;
			}
			case 243:
			{
				value ^= -1258702719 ^ salt;
				int num22 = value >>> 23;
				uint num23 = (uint)(value << 9);
				value = num22 | (int)num23;
				value -= 656680947 + _secretKey[75];
				return value;
			}
			case 244:
			{
				int num20 = value >>> 19;
				uint num21 = (uint)(value << 13);
				value = num20 | (int)num21;
				value = (value - _secretKey[191]) * -883345609;
				value ^= 0x569A5BB ^ salt;
				return value;
			}
			case 245:
			{
				value ^= 0x5ED4688 ^ salt;
				int num18 = value >>> 16;
				uint num19 = (uint)(value << 16);
				value = num18 | (int)num19;
				value -= -532913580 + _secretKey[15];
				return value;
			}
			case 246:
			{
				int num16 = value >>> 22;
				uint num17 = (uint)(value << 10);
				value = num16 | (int)num17;
				value ^= 0x57B6D078 ^ salt;
				value = (value - _secretKey[230]) * -599880499;
				return value;
			}
			case 247:
			{
				int num14 = value >>> 26;
				uint num15 = (uint)(value << 6);
				value = num14 | (int)num15;
				value = (value - _secretKey[15]) * -1447936463;
				value ^= 0x73B5FAC5 ^ salt;
				return value;
			}
			case 248:
			{
				value ^= 0x79E59D55 ^ salt;
				int num12 = value >>> 18;
				uint num13 = (uint)(value << 14);
				value = num12 | (int)num13;
				value -= 883137918 + _secretKey[96];
				return value;
			}
			case 249:
			{
				int num9 = (value - salt) ^ _secretKey[165];
				uint num10 = (uint)num9 >> 13;
				uint num11 = (uint)(num9 << 19);
				value = (int)(num10 | num11);
				return value;
			}
			case 250:
				value = ((value - -394947456) ^ salt) - _secretKey[96];
				return value;
			case 251:
			{
				int num6 = (value - salt) ^ _secretKey[93];
				uint num7 = (uint)num6 >> 18;
				uint num8 = (uint)(num6 << 14);
				value = (int)(num7 | num8);
				return value;
			}
			case 252:
				value = ((value - 1917332797) ^ salt) - _secretKey[69];
				return value;
			case 253:
			{
				int num4 = value >>> 14;
				uint num5 = (uint)(value << 18);
				value = num4 | (int)num5;
				value ^= -1509317223 ^ salt;
				value -= 1006809939 + _secretKey[113];
				return value;
			}
			case 254:
			{
				int num = (value - salt) ^ _secretKey[170];
				uint num2 = (uint)num >> 9;
				uint num3 = (uint)(num << 23);
				value = (int)(num2 | num3);
				return value;
			}
			case 255:
				value = ((value - 683715132) ^ salt) - _secretKey[138];
				return value;
			default:
				throw new Exception($"Invalid opCode:{opCode}");
			}
		}
	}
}
