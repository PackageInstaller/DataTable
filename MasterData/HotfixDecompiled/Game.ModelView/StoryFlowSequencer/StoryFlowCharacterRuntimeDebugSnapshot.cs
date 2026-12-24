namespace StoryFlowSequencer
{
	public readonly struct StoryFlowCharacterRuntimeDebugSnapshot
	{
		public readonly GameObject actor;

		public readonly bool hasContext;

		public readonly bool hasAnimationGraph;

		public readonly bool hasActivePerformanceSession;

		public readonly int activePerformanceSessionCount;

		public readonly int contextOwnerCount;

		public readonly int submissionCount;

		public readonly int resolvedLayerCount;

		public readonly int graphLayerCount;

		public readonly bool hasPendingSubmissionChanges;

		public readonly bool needsRealtimeEvaluation;

		public readonly int staleOwnerTicketCount;

		public readonly StoryFlowRuntimeOwnerDebugSnapshot[] owners;

		public readonly StoryFlowRuntimeSubmissionDebugSnapshot[] submissions;

		public readonly StoryFlowRuntimeResolvedLayerDebugSnapshot[] resolvedLayers;

		internal static StoryFlowCharacterRuntimeDebugSnapshot Create(GameObject actor, bool hasAnimationGraph, bool hasActivePerformanceSession, int activePerformanceSessionCount, StoryFlowCharacterRuntimeContext context)
		{
			int num = 0;
			GameObject gameObject20 = default;
			int num146 = default;
			int num148 = default;
			int num150 = default;
			int num152 = default;
			int num154 = default;
			bool flag = default;
			int num31 = default;
			int num29 = default;
			int num27 = default;
			int num25 = default;
			int num23 = default;
			GameObject gameObject5 = default;
			GameObject gameObject13 = default;
			int num95 = default;
			int num94 = default;
			int num93 = default;
			int num92 = default;
			int num91 = default;
			int num90 = default;
			int num89 = default;
			GameObject gameObject34 = default;
			int num291 = default;
			int num290 = default;
			int num289 = default;
			int num288 = default;
			int num287 = default;
			int num286 = default;
			int num285 = default;
			int num284 = default;
			int num283 = default;
			int num282 = default;
			int num281 = default;
			StoryFlowRuntimeOwnerDebugSnapshot[] array14 = default;
			StoryFlowRuntimeOwnerDebugSnapshot[] array16 = default;
			int num313 = default;
			int num311 = default;
			int num309 = default;
			int num307 = default;
			int num305 = default;
			int num303 = default;
			int num301 = default;
			int num299 = default;
			int num297 = default;
			int num295 = default;
			int num293 = default;
			GameObject gameObject36 = default;
			GameObject gameObject26 = default;
			int num208 = default;
			int num207 = default;
			int num206 = default;
			int num205 = default;
			int num204 = default;
			int num203 = default;
			int num202 = default;
			int num201 = default;
			int num200 = default;
			int num199 = default;
			int num198 = default;
			StoryFlowRuntimeOwnerDebugSnapshot[] array9 = default;
			StoryFlowRuntimeSubmissionDebugSnapshot[] array8 = default;
			GameObject gameObject18 = default;
			int num144 = default;
			int num143 = default;
			int num142 = default;
			int num141 = default;
			int num140 = default;
			int num139 = default;
			int num138 = default;
			int num137 = default;
			int num136 = default;
			int num135 = default;
			GameObject gameObject12 = default;
			int num76 = default;
			int num78 = default;
			int num80 = default;
			int num82 = default;
			int num84 = default;
			int num86 = default;
			int num88 = default;
			GameObject gameObject8 = default;
			int num56 = default;
			int num55 = default;
			int num54 = default;
			int num53 = default;
			int num52 = default;
			int num51 = default;
			int num50 = default;
			int num49 = default;
			GameObject gameObject3 = default;
			int num14 = default;
			int num16 = default;
			int num18 = default;
			int num20 = default;
			GameObject gameObject9 = default;
			int num73 = default;
			int num71 = default;
			int num69 = default;
			int num67 = default;
			int num65 = default;
			int num63 = default;
			int num61 = default;
			int num59 = default;
			int num57 = default;
			int num113 = default;
			int num111 = default;
			int num109 = default;
			int num107 = default;
			int num105 = default;
			int num103 = default;
			int num101 = default;
			int num99 = default;
			int num97 = default;
			GameObject gameObject15 = default;
			GameObject gameObject33 = default;
			int num280 = default;
			int num279 = default;
			int num278 = default;
			int num277 = default;
			int num276 = default;
			int num275 = default;
			int num174 = default;
			int num172 = default;
			int num170 = default;
			int num168 = default;
			int num166 = default;
			int num164 = default;
			GameObject gameObject23 = default;
			GameObject gameObject30 = default;
			int num252 = default;
			int num251 = default;
			int num250 = default;
			int num249 = default;
			int num248 = default;
			int num247 = default;
			int num246 = default;
			int num245 = default;
			int num244 = default;
			int num243 = default;
			int num242 = default;
			GameObject gameObject28 = default;
			int num230 = default;
			int num229 = default;
			int num228 = default;
			int num227 = default;
			int num226 = default;
			int num225 = default;
			int num224 = default;
			int num223 = default;
			int num222 = default;
			int num221 = default;
			int num220 = default;
			GameObject gameObject25 = default;
			int num177 = default;
			int num179 = default;
			int num181 = default;
			int num183 = default;
			int num185 = default;
			int num187 = default;
			int num189 = default;
			int num191 = default;
			int num193 = default;
			int num195 = default;
			int num197 = default;
			StoryFlowRuntimeOwnerDebugSnapshot[] array5 = default;
			StoryFlowRuntimeSubmissionDebugSnapshot[] array7 = default;
			GameObject gameObject17 = default;
			int num116 = default;
			int num118 = default;
			int num120 = default;
			int num122 = default;
			int num124 = default;
			int num126 = default;
			int num128 = default;
			int num130 = default;
			int num132 = default;
			int num134 = default;
			GameObject gameObject7 = default;
			int num34 = default;
			int num36 = default;
			int num38 = default;
			int num40 = default;
			int num42 = default;
			int num44 = default;
			int num46 = default;
			int num48 = default;
			GameObject gameObject = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			int num7 = default;
			int num8 = default;
			int num9 = default;
			int num10 = default;
			int num11 = default;
			int num12 = default;
			StoryFlowRuntimeOwnerDebugSnapshot[] array = default;
			StoryFlowRuntimeSubmissionDebugSnapshot[] array2 = default;
			StoryFlowRuntimeResolvedLayerDebugSnapshot[] array3 = default;
			while (true)
			{
				GameObject gameObject21;
				int num155;
				int num156;
				int num157;
				int num158;
				int num159;
				int num160;
				int num161;
				int num162;
				GameObject gameObject31;
				int num253;
				int num254;
				int num255;
				int num256;
				int num257;
				int num258;
				int num259;
				int num260;
				int num261;
				int num262;
				int num263;
				StoryFlowRuntimeOwnerDebugSnapshot[] array10;
				StoryFlowRuntimeSubmissionDebugSnapshot[] array11;
				StoryFlowRuntimeResolvedLayerDebugSnapshot[] array12;
				GameObject gameObject4;
				int num22;
				int num24;
				int num26;
				int num28;
				int num30;
				int num32;
				GameObject gameObject27;
				int num209;
				int num210;
				int num211;
				int num212;
				int num213;
				int num214;
				int num215;
				int num216;
				int num217;
				int num218;
				int num219;
				GameObject gameObject10;
				int num74;
				int num72;
				int num70;
				int num68;
				int num66;
				int num64;
				int num62;
				int num60;
				int num58;
				GameObject gameObject2;
				int num13;
				int num15;
				int num17;
				int num19;
				int num21;
				GameObject gameObject35;
				int num292;
				int num294;
				int num296;
				int num298;
				int num300;
				int num302;
				int num304;
				int num306;
				int num308;
				int num310;
				int num312;
				StoryFlowRuntimeOwnerDebugSnapshot[] array15;
				StoryFlowRuntimeSubmissionDebugSnapshot[] array17;
				GameObject gameObject32;
				int num264;
				int num265;
				int num266;
				int num267;
				int num268;
				int num269;
				int num270;
				int num271;
				int num272;
				int num273;
				int num274;
				StoryFlowRuntimeOwnerDebugSnapshot[] array13;
				GameObject gameObject22;
				int num163;
				int num165;
				int num167;
				int num169;
				int num171;
				int num173;
				int num175;
				GameObject gameObject14;
				int num96;
				int num98;
				int num100;
				int num102;
				int num104;
				int num106;
				int num108;
				int num110;
				int num112;
				int num114;
				switch (num)
				{
				case 16:
				{
					GameObject gameObject19 = gameObject20;
					int num145 = num146;
					int num147 = num148;
					int num149 = num150;
					int num151 = num152;
					int num153 = num154;
					if (!flag)
					{
						num31 = num153;
						num29 = num151;
						num27 = num149;
						num25 = num147;
						num23 = num145;
						gameObject5 = gameObject19;
						num = 3;
					}
					else
					{
						num31 = num153;
						num29 = num151;
						num27 = num149;
						num25 = num147;
						num23 = num145;
						gameObject5 = gameObject19;
						num = 1;
					}
					break;
				}
				case 7:
					gameObject21 = gameObject13;
					num155 = num95;
					num156 = num94;
					num157 = num93;
					num158 = num92;
					num159 = num91;
					num160 = num90;
					num161 = num89;
					num162 = ((StoryFlowCharacterRuntimeContext)(context)).graphLayerCount;
					goto IL_0579;
				case 22:
				{
					GameObject gameObject39 = gameObject34;
					int num329 = num291;
					int num330 = num290;
					int num331 = num289;
					int num332 = num288;
					int num333 = num287;
					int num334 = num286;
					int num335 = num285;
					int num336 = num284;
					int num337 = num283;
					int num338 = num282;
					int num339 = num281;
					StoryFlowRuntimeOwnerDebugSnapshot[] array18 = array14;
					if (!flag)
					{
						array16 = array18;
						num313 = num339;
						num311 = num338;
						num309 = num337;
						num307 = num336;
						num305 = num335;
						num303 = num334;
						num301 = num333;
						num299 = num332;
						num297 = num331;
						num295 = num330;
						num293 = num329;
						gameObject36 = gameObject39;
						num = 10;
					}
					else
					{
						array16 = array18;
						num313 = num339;
						num311 = num338;
						num309 = num337;
						num307 = num336;
						num305 = num335;
						num303 = num334;
						num301 = num333;
						num299 = num332;
						num297 = num331;
						num295 = num330;
						num293 = num329;
						gameObject36 = gameObject39;
						num = 14;
					}
					break;
				}
				case 8:
					gameObject21 = gameObject13;
					num155 = num95;
					num156 = num94;
					num157 = num93;
					num158 = num92;
					num159 = num91;
					num160 = num90;
					num161 = num89;
					num162 = 0;
					goto IL_0579;
				case 6:
					gameObject31 = gameObject26;
					num253 = num208;
					num254 = num207;
					num255 = num206;
					num256 = num205;
					num257 = num204;
					num258 = num203;
					num259 = num202;
					num260 = num201;
					num261 = num200;
					num262 = num199;
					num263 = num198;
					array10 = array9;
					array11 = array8;
					array12 = StoryFlowRuntimeResolvedLayerDebugSnapshot.EmptyArray;
					goto IL_07dd;
				case 3:
					gameObject4 = gameObject5;
					num22 = num23;
					num24 = num25;
					num26 = num27;
					num28 = num29;
					num30 = num31;
					num32 = 0;
					goto IL_04dd;
				case 15:
					gameObject31 = gameObject26;
					num253 = num208;
					num254 = num207;
					num255 = num206;
					num256 = num205;
					num257 = num204;
					num258 = num203;
					num259 = num202;
					num260 = num201;
					num261 = num200;
					num262 = num199;
					num263 = num198;
					array10 = array9;
					array11 = array8;
					array12 = ((StoryFlowCharacterRuntimeContext)(context)).CreateResolvedLayerDebugSnapshots();
					goto IL_07dd;
				case 4:
					gameObject27 = gameObject18;
					num209 = num144;
					num210 = num143;
					num211 = num142;
					num212 = num141;
					num213 = num140;
					num214 = num139;
					num215 = num138;
					num216 = num137;
					num217 = num136;
					num218 = num135;
					num219 = ((StoryFlowCharacterRuntimeContext)(context)).totalStaleOwnerTicketCount;
					goto IL_0690;
				case 27:
				{
					GameObject gameObject11 = gameObject12;
					int num75 = num76;
					int num77 = num78;
					int num79 = num80;
					int num81 = num82;
					int num83 = num84;
					int num85 = num86;
					int num87 = num88;
					if (!flag)
					{
						num89 = num87;
						num90 = num85;
						num91 = num83;
						num92 = num81;
						num93 = num79;
						num94 = num77;
						num95 = num75;
						gameObject13 = gameObject11;
						num = 8;
					}
					else
					{
						num89 = num87;
						num90 = num85;
						num91 = num83;
						num92 = num81;
						num93 = num79;
						num94 = num77;
						num95 = num75;
						gameObject13 = gameObject11;
						num = 7;
					}
					break;
				}
				case 9:
					gameObject10 = gameObject8;
					num74 = num56;
					num72 = num55;
					num70 = num54;
					num68 = num53;
					num66 = num52;
					num64 = num51;
					num62 = num50;
					num60 = num49;
					num58 = (((StoryFlowCharacterRuntimeContext)(context)).hasPendingSubmissionChanges ? 1 : 0);
					goto IL_05d0;
				case 11:
					gameObject2 = gameObject3;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					num19 = num20;
					num21 = ((StoryFlowCharacterRuntimeContext)(context)).ownerCount;
					goto IL_0498;
				case 23:
					gameObject10 = gameObject8;
					num74 = num56;
					num72 = num55;
					num70 = num54;
					num68 = num53;
					num66 = num52;
					num64 = num51;
					num62 = num50;
					num60 = num49;
					num58 = 0;
					goto IL_05d0;
				case 25:
				{
					GameObject gameObject38 = gameObject9;
					int num320 = num73;
					int num321 = num71;
					int num322 = num69;
					int num323 = num67;
					int num324 = num65;
					int num325 = num63;
					int num326 = num61;
					int num327 = num59;
					int num328 = num57;
					if (flag)
					{
						num113 = num328;
						num111 = num327;
						num109 = num326;
						num107 = num325;
						num105 = num324;
						num103 = num323;
						num101 = num322;
						num99 = num321;
						num97 = num320;
						gameObject15 = gameObject38;
						num = 21;
					}
					else
					{
						num113 = num328;
						num111 = num327;
						num109 = num326;
						num107 = num325;
						num105 = num324;
						num103 = num323;
						num101 = num322;
						num99 = num321;
						num97 = num320;
						gameObject15 = gameObject38;
						num = 12;
					}
					break;
				}
				case 14:
					gameObject35 = gameObject36;
					num292 = num293;
					num294 = num295;
					num296 = num297;
					num298 = num299;
					num300 = num301;
					num302 = num303;
					num304 = num305;
					num306 = num307;
					num308 = num309;
					num310 = num311;
					num312 = num313;
					array15 = array16;
					array17 = ((StoryFlowCharacterRuntimeContext)(context)).CreateSubmissionDebugSnapshots();
					goto IL_0768;
				case 5:
				{
					GameObject gameObject37 = gameObject33;
					int num314 = num280;
					int num315 = num279;
					int num316 = num278;
					int num317 = num277;
					int num318 = num276;
					int num319 = num275;
					if (!flag)
					{
						num174 = num319;
						num172 = num318;
						num170 = num317;
						num168 = num316;
						num166 = num315;
						num164 = num314;
						gameObject23 = gameObject37;
						num = 18;
					}
					else
					{
						num174 = num319;
						num172 = num318;
						num170 = num317;
						num168 = num316;
						num166 = num315;
						num164 = num314;
						gameObject23 = gameObject37;
						num = 29;
					}
					break;
				}
				case 10:
					gameObject35 = gameObject36;
					num292 = num293;
					num294 = num295;
					num296 = num297;
					num298 = num299;
					num300 = num301;
					num302 = num303;
					num304 = num305;
					num306 = num307;
					num308 = num309;
					num310 = num311;
					num312 = num313;
					array15 = array16;
					array17 = StoryFlowRuntimeSubmissionDebugSnapshot.EmptyArray;
					goto IL_0768;
				case 26:
					gameObject27 = gameObject18;
					num209 = num144;
					num210 = num143;
					num211 = num142;
					num212 = num141;
					num213 = num140;
					num214 = num139;
					num215 = num138;
					num216 = num137;
					num217 = num136;
					num218 = num135;
					num219 = 0;
					goto IL_0690;
				case 17:
					gameObject32 = gameObject30;
					num264 = num252;
					num265 = num251;
					num266 = num250;
					num267 = num249;
					num268 = num248;
					num269 = num247;
					num270 = num246;
					num271 = num245;
					num272 = num244;
					num273 = num243;
					num274 = num242;
					array13 = StoryFlowRuntimeOwnerDebugSnapshot.EmptyArray;
					goto IL_06f9;
				case 18:
					gameObject22 = gameObject23;
					num163 = num164;
					num165 = num166;
					num167 = num168;
					num169 = num170;
					num171 = num172;
					num173 = num174;
					num175 = 0;
					goto IL_0528;
				default:
				{
					flag = context != null;
					bool flag2 = flag;
					bool flag3 = hasAnimationGraph;
					bool flag4 = hasActivePerformanceSession;
					if (!flag)
					{
						num20 = activePerformanceSessionCount;
						num18 = (flag4 ? 1 : 0);
						num16 = (flag3 ? 1 : 0);
						num14 = (flag2 ? 1 : 0);
						gameObject3 = actor;
						num = 30;
					}
					else
					{
						num20 = activePerformanceSessionCount;
						num18 = (flag4 ? 1 : 0);
						num16 = (flag3 ? 1 : 0);
						num14 = (flag2 ? 1 : 0);
						gameObject3 = actor;
						num = 11;
					}
					break;
				}
				case 2:
					gameObject32 = gameObject30;
					num264 = num252;
					num265 = num251;
					num266 = num250;
					num267 = num249;
					num268 = num248;
					num269 = num247;
					num270 = num246;
					num271 = num245;
					num272 = num244;
					num273 = num243;
					num274 = num242;
					array13 = ((StoryFlowCharacterRuntimeContext)(context)).CreateOwnerDebugSnapshots();
					goto IL_06f9;
				case 20:
				{
					GameObject gameObject29 = gameObject28;
					int num231 = num230;
					int num232 = num229;
					int num233 = num228;
					int num234 = num227;
					int num235 = num226;
					int num236 = num225;
					int num237 = num224;
					int num238 = num223;
					int num239 = num222;
					int num240 = num221;
					int num241 = num220;
					if (!flag)
					{
						num242 = num241;
						num243 = num240;
						num244 = num239;
						num245 = num238;
						num246 = num237;
						num247 = num236;
						num248 = num235;
						num249 = num234;
						num250 = num233;
						num251 = num232;
						num252 = num231;
						gameObject30 = gameObject29;
						num = 17;
					}
					else
					{
						num242 = num241;
						num243 = num240;
						num244 = num239;
						num245 = num238;
						num246 = num237;
						num247 = num236;
						num248 = num235;
						num249 = num234;
						num250 = num233;
						num251 = num232;
						num252 = num231;
						gameObject30 = gameObject29;
						num = 2;
					}
					break;
				}
				case 21:
					gameObject14 = gameObject15;
					num96 = num97;
					num98 = num99;
					num100 = num101;
					num102 = num103;
					num104 = num105;
					num106 = num107;
					num108 = num109;
					num110 = num111;
					num112 = num113;
					num114 = (((StoryFlowCharacterRuntimeContext)(context)).needsRealtimeEvaluation ? 1 : 0);
					goto IL_062d;
				case 19:
				{
					GameObject gameObject24 = gameObject25;
					int num176 = num177;
					int num178 = num179;
					int num180 = num181;
					int num182 = num183;
					int num184 = num185;
					int num186 = num187;
					int num188 = num189;
					int num190 = num191;
					int num192 = num193;
					int num194 = num195;
					int num196 = num197;
					StoryFlowRuntimeOwnerDebugSnapshot[] array4 = array5;
					StoryFlowRuntimeSubmissionDebugSnapshot[] array6 = array7;
					if (!flag)
					{
						array8 = array6;
						array9 = array4;
						num198 = num196;
						num199 = num194;
						num200 = num192;
						num201 = num190;
						num202 = num188;
						num203 = num186;
						num204 = num184;
						num205 = num182;
						num206 = num180;
						num207 = num178;
						num208 = num176;
						gameObject26 = gameObject24;
						num = 6;
					}
					else
					{
						array8 = array6;
						array9 = array4;
						num198 = num196;
						num199 = num194;
						num200 = num192;
						num201 = num190;
						num202 = num188;
						num203 = num186;
						num204 = num184;
						num205 = num182;
						num206 = num180;
						num207 = num178;
						num208 = num176;
						gameObject26 = gameObject24;
						num = 15;
					}
					break;
				}
				case 29:
					gameObject22 = gameObject23;
					num163 = num164;
					num165 = num166;
					num167 = num168;
					num169 = num170;
					num171 = num172;
					num173 = num174;
					num175 = ((StoryFlowCharacterRuntimeContext)(context)).resolvedLayerCount;
					goto IL_0528;
				case 13:
				{
					GameObject gameObject16 = gameObject17;
					int num115 = num116;
					int num117 = num118;
					int num119 = num120;
					int num121 = num122;
					int num123 = num124;
					int num125 = num126;
					int num127 = num128;
					int num129 = num130;
					int num131 = num132;
					int num133 = num134;
					if (!flag)
					{
						num135 = num133;
						num136 = num131;
						num137 = num129;
						num138 = num127;
						num139 = num125;
						num140 = num123;
						num141 = num121;
						num142 = num119;
						num143 = num117;
						num144 = num115;
						gameObject18 = gameObject16;
						num = 26;
					}
					else
					{
						num135 = num133;
						num136 = num131;
						num137 = num129;
						num138 = num127;
						num139 = num125;
						num140 = num123;
						num141 = num121;
						num142 = num119;
						num143 = num117;
						num144 = num115;
						gameObject18 = gameObject16;
						num = 4;
					}
					break;
				}
				case 12:
					gameObject14 = gameObject15;
					num96 = num97;
					num98 = num99;
					num100 = num101;
					num102 = num103;
					num104 = num105;
					num106 = num107;
					num108 = num109;
					num110 = num111;
					num112 = num113;
					num114 = 0;
					goto IL_062d;
				case 28:
				{
					GameObject gameObject6 = gameObject7;
					int num33 = num34;
					int num35 = num36;
					int num37 = num38;
					int num39 = num40;
					int num41 = num42;
					int num43 = num44;
					int num45 = num46;
					int num47 = num48;
					if (flag)
					{
						num49 = num47;
						num50 = num45;
						num51 = num43;
						num52 = num41;
						num53 = num39;
						num54 = num37;
						num55 = num35;
						num56 = num33;
						gameObject8 = gameObject6;
						num = 9;
					}
					else
					{
						num49 = num47;
						num50 = num45;
						num51 = num43;
						num52 = num41;
						num53 = num39;
						num54 = num37;
						num55 = num35;
						num56 = num33;
						gameObject8 = gameObject6;
						num = 23;
					}
					break;
				}
				case 1:
					gameObject4 = gameObject5;
					num22 = num23;
					num24 = num25;
					num26 = num27;
					num28 = num29;
					num30 = num31;
					num32 = ((StoryFlowCharacterRuntimeContext)(context)).submissionCount;
					goto IL_04dd;
				case 30:
					gameObject2 = gameObject3;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					num19 = num20;
					num21 = 0;
					goto IL_0498;
				case 24:
					{
						return new StoryFlowCharacterRuntimeDebugSnapshot(gameObject, (byte)num2 != 0, (byte)num3 != 0, (byte)num4 != 0, num5, num6, num7, num8, num9, (byte)num10 != 0, (byte)num11 != 0, num12, array, array2, array3);
					}
					IL_05d0:
					num57 = num58;
					num59 = num60;
					num61 = num62;
					num63 = num64;
					num65 = num66;
					num67 = num68;
					num69 = num70;
					num71 = num72;
					num73 = num74;
					gameObject9 = gameObject10;
					num = 25;
					break;
					IL_0690:
					num220 = num219;
					num221 = num218;
					num222 = num217;
					num223 = num216;
					num224 = num215;
					num225 = num214;
					num226 = num213;
					num227 = num212;
					num228 = num211;
					num229 = num210;
					num230 = num209;
					gameObject28 = gameObject27;
					num = 20;
					break;
					IL_062d:
					num134 = num114;
					num132 = num112;
					num130 = num110;
					num128 = num108;
					num126 = num106;
					num124 = num104;
					num122 = num102;
					num120 = num100;
					num118 = num98;
					num116 = num96;
					gameObject17 = gameObject14;
					num = 13;
					break;
					IL_04dd:
					num275 = num32;
					num276 = num30;
					num277 = num28;
					num278 = num26;
					num279 = num24;
					num280 = num22;
					gameObject33 = gameObject4;
					num = 5;
					break;
					IL_0528:
					num88 = num175;
					num86 = num173;
					num84 = num171;
					num82 = num169;
					num80 = num167;
					num78 = num165;
					num76 = num163;
					gameObject12 = gameObject22;
					num = 27;
					break;
					IL_06f9:
					array14 = array13;
					num281 = num274;
					num282 = num273;
					num283 = num272;
					num284 = num271;
					num285 = num270;
					num286 = num269;
					num287 = num268;
					num288 = num267;
					num289 = num266;
					num290 = num265;
					num291 = num264;
					gameObject34 = gameObject32;
					num = 22;
					break;
					IL_07dd:
					array3 = array12;
					array2 = array11;
					array = array10;
					num12 = num263;
					num11 = num262;
					num10 = num261;
					num9 = num260;
					num8 = num259;
					num7 = num258;
					num6 = num257;
					num5 = num256;
					num4 = num255;
					num3 = num254;
					num2 = num253;
					gameObject = gameObject31;
					num = 24;
					break;
					IL_0768:
					array7 = array17;
					array5 = array15;
					num197 = num312;
					num195 = num310;
					num193 = num308;
					num191 = num306;
					num189 = num304;
					num187 = num302;
					num185 = num300;
					num183 = num298;
					num181 = num296;
					num179 = num294;
					num177 = num292;
					gameObject25 = gameObject35;
					num = 19;
					break;
					IL_0579:
					num48 = num162;
					num46 = num161;
					num44 = num160;
					num42 = num159;
					num40 = num158;
					num38 = num157;
					num36 = num156;
					num34 = num155;
					gameObject7 = gameObject21;
					num = 28;
					break;
					IL_0498:
					num154 = num21;
					num152 = num19;
					num150 = num17;
					num148 = num15;
					num146 = num13;
					gameObject20 = gameObject2;
					num = 16;
					break;
				}
			}
		}

		private StoryFlowCharacterRuntimeDebugSnapshot(GameObject actor, bool hasContext, bool hasAnimationGraph, bool hasActivePerformanceSession, int activePerformanceSessionCount, int contextOwnerCount, int submissionCount, int resolvedLayerCount, int graphLayerCount, bool hasPendingSubmissionChanges, bool needsRealtimeEvaluation, int staleOwnerTicketCount, StoryFlowRuntimeOwnerDebugSnapshot[] owners, StoryFlowRuntimeSubmissionDebugSnapshot[] submissions, StoryFlowRuntimeResolvedLayerDebugSnapshot[] resolvedLayers)
		{
			int num = 9;
			ref StoryFlowCharacterRuntimeDebugSnapshot reference7 = default;
			ref StoryFlowCharacterRuntimeDebugSnapshot reference9 = default;
			StoryFlowRuntimeSubmissionDebugSnapshot[] array6 = default;
			ref StoryFlowCharacterRuntimeDebugSnapshot reference5 = default;
			ref StoryFlowCharacterRuntimeDebugSnapshot reference3 = default;
			ref StoryFlowCharacterRuntimeDebugSnapshot reference8 = default;
			StoryFlowRuntimeOwnerDebugSnapshot[] array5 = default;
			ref StoryFlowCharacterRuntimeDebugSnapshot reference = default;
			StoryFlowRuntimeResolvedLayerDebugSnapshot[] array = default;
			while (true)
			{
				ref StoryFlowCharacterRuntimeDebugSnapshot reference6;
				StoryFlowRuntimeSubmissionDebugSnapshot[] array4;
				ref StoryFlowCharacterRuntimeDebugSnapshot reference2;
				StoryFlowRuntimeOwnerDebugSnapshot[] array2;
				ref StoryFlowCharacterRuntimeDebugSnapshot reference4;
				StoryFlowRuntimeResolvedLayerDebugSnapshot[] array3;
				switch (num)
				{
				case 7:
					reference6 = ref reference7;
					array4 = (StoryFlowRuntimeSubmissionDebugSnapshot[])submissions.Clone();
					goto IL_0157;
				case 2:
					reference9.submissions = array6;
					if (resolvedLayers == null)
					{
						reference5 = ref this;
						num = 6;
					}
					else
					{
						reference5 = ref this;
						num = 1;
					}
					continue;
				case 8:
					reference2 = ref reference3;
					array2 = StoryFlowRuntimeOwnerDebugSnapshot.EmptyArray;
					goto IL_0130;
				case 4:
					reference8.owners = array5;
					if (submissions == null)
					{
						reference7 = ref this;
						num = 0;
					}
					else
					{
						reference7 = ref this;
						num = 7;
					}
					continue;
				case 0:
					reference6 = ref reference7;
					array4 = StoryFlowRuntimeSubmissionDebugSnapshot.EmptyArray;
					goto IL_0157;
				case 1:
					reference4 = ref reference5;
					array3 = (StoryFlowRuntimeResolvedLayerDebugSnapshot[])resolvedLayers.Clone();
					goto IL_0180;
				case 6:
					reference4 = ref reference5;
					array3 = StoryFlowRuntimeResolvedLayerDebugSnapshot.EmptyArray;
					goto IL_0180;
				case 3:
					reference2 = ref reference3;
					array2 = (StoryFlowRuntimeOwnerDebugSnapshot[])owners.Clone();
					goto IL_0130;
				case 5:
					{
						reference.resolvedLayers = array;
						return;
					}
					IL_0180:
					array = array3;
					reference = ref reference4;
					num = 5;
					continue;
					IL_0130:
					array5 = array2;
					reference8 = ref reference2;
					num = 4;
					continue;
					IL_0157:
					array6 = array4;
					reference9 = ref reference6;
					num = 2;
					continue;
				}
				this.actor = actor;
				this.hasContext = hasContext;
				this.hasAnimationGraph = hasAnimationGraph;
				this.hasActivePerformanceSession = hasActivePerformanceSession;
				this.activePerformanceSessionCount = activePerformanceSessionCount;
				this.contextOwnerCount = contextOwnerCount;
				this.submissionCount = submissionCount;
				this.resolvedLayerCount = resolvedLayerCount;
				this.graphLayerCount = graphLayerCount;
				this.hasPendingSubmissionChanges = hasPendingSubmissionChanges;
				this.needsRealtimeEvaluation = needsRealtimeEvaluation;
				this.staleOwnerTicketCount = staleOwnerTicketCount;
				if (owners == null)
				{
					reference3 = ref this;
					num = 8;
				}
				else
				{
					reference3 = ref this;
					num = 3;
				}
			}
		}
	}
}
