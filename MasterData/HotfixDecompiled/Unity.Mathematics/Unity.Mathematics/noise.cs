namespace Unity.Mathematics
{
	[Il2CppEagerStaticClassConstruction]
	public static class noise
	{
		public static float2 cellular(float2 P)
		{
			float2 float5 = mod289(math.floor(P));
			float2 float6 = math.frac(P);
			float3 float7 = math.float3(-1f, 0f, 1f);
			float3 float8 = math.float3(-0.5f, 0.5f, 1.5f);
			float3 float9 = permute(float5.x + float7);
			float3 float10 = permute(float9.x + float5.y + float7);
			float3 float11 = math.frac(float10 * (1f / 7f)) - 1755f / 4095f;
			float3 float12 = mod7(math.floor(float10 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float3 float13 = float6.x + 0.5f + 1f * float11;
			float3 float14 = float6.y - float8 + 1f * float12;
			float3 x = float13 * float13 + float14 * float14;
			float3 float15 = permute(float9.y + float5.y + float7);
			float11 = math.frac(float15 * (1f / 7f)) - 1755f / 4095f;
			float12 = mod7(math.floor(float15 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float13 = float6.x - 0.5f + 1f * float11;
			float14 = float6.y - float8 + 1f * float12;
			float3 y = float13 * float13 + float14 * float14;
			float3 float16 = permute(float9.z + float5.y + float7);
			float11 = math.frac(float16 * (1f / 7f)) - 1755f / 4095f;
			float12 = mod7(math.floor(float16 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float13 = float6.x - 1.5f + 1f * float11;
			float14 = float6.y - float8 + 1f * float12;
			float3 y2 = float13 * float13 + float14 * float14;
			float3 x2 = math.min(x, y);
			y = math.max(x, y);
			y = math.min(y, y2);
			x = math.min(x2, y);
			y = math.max(x2, y);
			x.xy = ((x.x < x.y) ? x.xy : x.yx);
			x.xz = ((x.x < x.z) ? x.xz : x.zx);
			x.yz = math.min(x.yz, y.yz);
			x.y = math.min(x.y, x.z);
			x.y = math.min(x.y, y.x);
			return math.sqrt(x.xy);
		}

		public static float2 cellular2x2(float2 P)
		{
			float2 float5 = mod289(math.floor(P));
			float2 float6 = math.frac(P);
			float4 float7 = float6.x + math.float4(-0.5f, -1.5f, -0.5f, -1.5f);
			float4 float8 = float6.y + math.float4(-0.5f, -0.5f, -1.5f, -1.5f);
			float4 float9 = permute(permute(float5.x + math.float4(0f, 1f, 0f, 1f)) + float5.y + math.float4(0f, 0f, 1f, 1f));
			float4 float10 = mod7(float9) * (1f / 7f) + 1f / 14f;
			float4 float11 = mod7(math.floor(float9 * (1f / 7f))) * (1f / 7f) + 1f / 14f;
			float4 float12 = float7 + 0.8f * float10;
			float4 float13 = float8 + 0.8f * float11;
			float4 float14 = float12 * float12 + float13 * float13;
			float14.xy = ((float14.x < float14.y) ? float14.xy : float14.yx);
			float14.xz = ((float14.x < float14.z) ? float14.xz : float14.zx);
			float14.xw = ((float14.x < float14.w) ? float14.xw : float14.wx);
			float14.y = math.min(float14.y, float14.z);
			float14.y = math.min(float14.y, float14.w);
			return math.sqrt(float14.xy);
		}

		public static float2 cellular2x2x2(float3 P)
		{
			float3 float5 = mod289(math.floor(P));
			float3 float6 = math.frac(P);
			float4 float7 = float6.x + math.float4(0f, -1f, 0f, -1f);
			float4 float8 = float6.y + math.float4(0f, 0f, -1f, -1f);
			float4 float9 = permute(permute(float5.x + math.float4(0f, 1f, 0f, 1f)) + float5.y + math.float4(0f, 0f, 1f, 1f));
			float4 float10 = permute(float9 + float5.z);
			float4 float11 = permute(float9 + float5.z + math.float4(1f, 1f, 1f, 1f));
			float4 float12 = math.frac(float10 * (1f / 7f)) - 1755f / 4095f;
			float4 float13 = mod7(math.floor(float10 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float4 float14 = math.floor(float10 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float4 float15 = math.frac(float11 * (1f / 7f)) - 1755f / 4095f;
			float4 float16 = mod7(math.floor(float11 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float4 float17 = math.floor(float11 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float4 float18 = float7 + 0.8f * float12;
			float4 float19 = float8 + 0.8f * float13;
			float4 float20 = float6.z + 0.8f * float14;
			float4 float21 = float7 + 0.8f * float15;
			float4 float22 = float8 + 0.8f * float16;
			float4 float23 = float6.z - 1f + 0.8f * float17;
			float4 x = float18 * float18 + float19 * float19 + float20 * float20;
			float4 y = float21 * float21 + float22 * float22 + float23 * float23;
			float4 float24 = math.min(x, y);
			y = math.max(x, y);
			float24.xy = ((float24.x < float24.y) ? float24.xy : float24.yx);
			float24.xz = ((float24.x < float24.z) ? float24.xz : float24.zx);
			float24.xw = ((float24.x < float24.w) ? float24.xw : float24.wx);
			float24.yzw = math.min(float24.yzw, y.yzw);
			float24.y = math.min(float24.y, float24.z);
			float24.y = math.min(float24.y, float24.w);
			float24.y = math.min(float24.y, y.x);
			return math.sqrt(float24.xy);
		}

		public static float2 cellular(float3 P)
		{
			float3 float5 = mod289(math.floor(P));
			float3 float6 = math.frac(P) - 0.5f;
			float3 float7 = float6.x + math.float3(1f, 0f, -1f);
			float3 float8 = float6.y + math.float3(1f, 0f, -1f);
			float3 float9 = float6.z + math.float3(1f, 0f, -1f);
			float3 float10 = permute(float5.x + math.float3(-1f, 0f, 1f));
			float3 float11 = permute(float10 + float5.y - 1f);
			float3 float12 = permute(float10 + float5.y);
			float3 float13 = permute(float10 + float5.y + 1f);
			float3 float14 = permute(float11 + float5.z - 1f);
			float3 float15 = permute(float11 + float5.z);
			float3 float16 = permute(float11 + float5.z + 1f);
			float3 float17 = permute(float12 + float5.z - 1f);
			float3 float18 = permute(float12 + float5.z);
			float3 float19 = permute(float12 + float5.z + 1f);
			float3 float20 = permute(float13 + float5.z - 1f);
			float3 float21 = permute(float13 + float5.z);
			float3 float22 = permute(float13 + float5.z + 1f);
			float3 float23 = math.frac(float14 * (1f / 7f)) - 1755f / 4095f;
			float3 float24 = mod7(math.floor(float14 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float3 float25 = math.floor(float14 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float3 float26 = math.frac(float15 * (1f / 7f)) - 1755f / 4095f;
			float3 float27 = mod7(math.floor(float15 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float3 float28 = math.floor(float15 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float3 float29 = math.frac(float16 * (1f / 7f)) - 1755f / 4095f;
			float3 float30 = mod7(math.floor(float16 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float3 float31 = math.floor(float16 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float3 float32 = math.frac(float17 * (1f / 7f)) - 1755f / 4095f;
			float3 float33 = mod7(math.floor(float17 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float3 float34 = math.floor(float17 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float3 float35 = math.frac(float18 * (1f / 7f)) - 1755f / 4095f;
			float3 float36 = mod7(math.floor(float18 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float3 float37 = math.floor(float18 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float3 float38 = math.frac(float19 * (1f / 7f)) - 1755f / 4095f;
			float3 float39 = mod7(math.floor(float19 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float3 float40 = math.floor(float19 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float3 float41 = math.frac(float20 * (1f / 7f)) - 1755f / 4095f;
			float3 float42 = mod7(math.floor(float20 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float3 float43 = math.floor(float20 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float3 float44 = math.frac(float21 * (1f / 7f)) - 1755f / 4095f;
			float3 float45 = mod7(math.floor(float21 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float3 float46 = math.floor(float21 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float3 float47 = math.frac(float22 * (1f / 7f)) - 1755f / 4095f;
			float3 float48 = mod7(math.floor(float22 * (1f / 7f))) * (1f / 7f) - 1755f / 4095f;
			float3 float49 = math.floor(float22 * (1f / 49f)) * (1f / 6f) - 5f / 12f;
			float3 float50 = float7 + 1f * float23;
			float3 float51 = float8.x + 1f * float24;
			float3 float52 = float9.x + 1f * float25;
			float3 float53 = float7 + 1f * float26;
			float3 float54 = float8.x + 1f * float27;
			float3 float55 = float9.y + 1f * float28;
			float3 float56 = float7 + 1f * float29;
			float3 float57 = float8.x + 1f * float30;
			float3 float58 = float9.z + 1f * float31;
			float3 float59 = float7 + 1f * float32;
			float3 float60 = float8.y + 1f * float33;
			float3 float61 = float9.x + 1f * float34;
			float3 float62 = float7 + 1f * float35;
			float3 float63 = float8.y + 1f * float36;
			float3 float64 = float9.y + 1f * float37;
			float3 float65 = float7 + 1f * float38;
			float3 float66 = float8.y + 1f * float39;
			float3 float67 = float9.z + 1f * float40;
			float3 float68 = float7 + 1f * float41;
			float3 float69 = float8.z + 1f * float42;
			float3 float70 = float9.x + 1f * float43;
			float3 float71 = float7 + 1f * float44;
			float3 float72 = float8.z + 1f * float45;
			float3 float73 = float9.y + 1f * float46;
			float3 float74 = float7 + 1f * float47;
			float3 float75 = float8.z + 1f * float48;
			float3 float76 = float9.z + 1f * float49;
			float3 x = float50 * float50 + float51 * float51 + float52 * float52;
			float3 y = float53 * float53 + float54 * float54 + float55 * float55;
			float3 y2 = float56 * float56 + float57 * float57 + float58 * float58;
			float3 x2 = float59 * float59 + float60 * float60 + float61 * float61;
			float3 y3 = float62 * float62 + float63 * float63 + float64 * float64;
			float3 y4 = float65 * float65 + float66 * float66 + float67 * float67;
			float3 x3 = float68 * float68 + float69 * float69 + float70 * float70;
			float3 y5 = float71 * float71 + float72 * float72 + float73 * float73;
			float3 y6 = float74 * float74 + float75 * float75 + float76 * float76;
			float3 x4 = math.min(x, y);
			y = math.max(x, y);
			x = math.min(x4, y2);
			y2 = math.max(x4, y2);
			y = math.min(y, y2);
			float3 x5 = math.min(x2, y3);
			y3 = math.max(x2, y3);
			x2 = math.min(x5, y4);
			y4 = math.max(x5, y4);
			y3 = math.min(y3, y4);
			float3 x6 = math.min(x3, y5);
			y5 = math.max(x3, y5);
			x3 = math.min(x6, y6);
			y6 = math.max(x6, y6);
			y5 = math.min(y5, y6);
			float3 x7 = math.min(x, x2);
			x2 = math.max(x, x2);
			x = math.min(x7, x3);
			x3 = math.max(x7, x3);
			x.xy = ((x.x < x.y) ? x.xy : x.yx);
			x.xz = ((x.x < x.z) ? x.xz : x.zx);
			y = math.min(y, x2);
			y = math.min(y, y3);
			y = math.min(y, x3);
			y = math.min(y, y5);
			x.yz = math.min(x.yz, y.xy);
			x.y = math.min(x.y, y.z);
			x.y = math.min(x.y, x.z);
			return math.sqrt(x.xy);
		}

		public static float cnoise(float2 P)
		{
			float4 x = math.floor(P.xyxy) + math.float4(0f, 0f, 1f, 1f);
			float4 float5 = math.frac(P.xyxy) - math.float4(0f, 0f, 1f, 1f);
			x = mod289(x);
			float4 xzxz = x.xzxz;
			float4 yyww = x.yyww;
			float4 xzxz2 = float5.xzxz;
			float4 yyww2 = float5.yyww;
			float4 float6 = math.frac(permute(permute(xzxz) + yyww) * (1f / 41f)) * 2f - 1f;
			float4 float7 = math.abs(float6) - 0.5f;
			float4 float8 = math.floor(float6 + 0.5f);
			float4 float9 = float6 - float8;
			float2 float10 = math.float2(float9.x, float7.x);
			float2 float11 = math.float2(float9.y, float7.y);
			float2 float12 = math.float2(float9.z, float7.z);
			float2 float13 = math.float2(float9.w, float7.w);
			float4 float14 = taylorInvSqrt(math.float4(math.dot(float10, float10), math.dot(float12, float12), math.dot(float11, float11), math.dot(float13, float13)));
			float10 *= float14.x;
			float12 *= float14.y;
			float11 *= float14.z;
			float13 *= float14.w;
			float x2 = math.dot(float10, math.float2(xzxz2.x, yyww2.x));
			float x3 = math.dot(float11, math.float2(xzxz2.y, yyww2.y));
			float y = math.dot(float12, math.float2(xzxz2.z, yyww2.z));
			float y2 = math.dot(float13, math.float2(xzxz2.w, yyww2.w));
			float2 float15 = fade(float5.xy);
			float2 float16 = math.lerp(math.float2(x2, y), math.float2(x3, y2), float15.x);
			float num = math.lerp(float16.x, float16.y, float15.y);
			return 2.3f * num;
		}

		public static float pnoise(float2 P, float2 rep)
		{
			float4 x = math.floor(P.xyxy) + math.float4(0f, 0f, 1f, 1f);
			float4 float5 = math.frac(P.xyxy) - math.float4(0f, 0f, 1f, 1f);
			x = math.fmod(x, rep.xyxy);
			x = mod289(x);
			float4 xzxz = x.xzxz;
			float4 yyww = x.yyww;
			float4 xzxz2 = float5.xzxz;
			float4 yyww2 = float5.yyww;
			float4 float6 = math.frac(permute(permute(xzxz) + yyww) * (1f / 41f)) * 2f - 1f;
			float4 float7 = math.abs(float6) - 0.5f;
			float4 float8 = math.floor(float6 + 0.5f);
			float4 float9 = float6 - float8;
			float2 float10 = math.float2(float9.x, float7.x);
			float2 float11 = math.float2(float9.y, float7.y);
			float2 float12 = math.float2(float9.z, float7.z);
			float2 float13 = math.float2(float9.w, float7.w);
			float4 float14 = taylorInvSqrt(math.float4(math.dot(float10, float10), math.dot(float12, float12), math.dot(float11, float11), math.dot(float13, float13)));
			float10 *= float14.x;
			float12 *= float14.y;
			float11 *= float14.z;
			float13 *= float14.w;
			float x2 = math.dot(float10, math.float2(xzxz2.x, yyww2.x));
			float x3 = math.dot(float11, math.float2(xzxz2.y, yyww2.y));
			float y = math.dot(float12, math.float2(xzxz2.z, yyww2.z));
			float y2 = math.dot(float13, math.float2(xzxz2.w, yyww2.w));
			float2 float15 = fade(float5.xy);
			float2 float16 = math.lerp(math.float2(x2, y), math.float2(x3, y2), float15.x);
			float num = math.lerp(float16.x, float16.y, float15.y);
			return 2.3f * num;
		}

		public static float cnoise(float3 P)
		{
			float3 float5 = math.floor(P);
			float3 x = float5 + math.float3(1f);
			float5 = mod289(float5);
			x = mod289(x);
			float3 float6 = math.frac(P);
			float3 y = float6 - math.float3(1f);
			float4 x2 = math.float4(float5.x, x.x, float5.x, x.x);
			float4 float7 = math.float4(float5.yy, x.yy);
			float4 zzzz = float5.zzzz;
			float4 zzzz2 = x.zzzz;
			float4 float8 = permute(permute(x2) + float7);
			float4 float9 = permute(float8 + zzzz);
			float4 float10 = permute(float8 + zzzz2);
			float4 x3 = float9 * (1f / 7f);
			float4 x4 = math.frac(math.floor(x3) * (1f / 7f)) - 0.5f;
			x3 = math.frac(x3);
			float4 y2 = math.float4(0.5f) - math.abs(x3) - math.abs(x4);
			float4 float11 = math.step(y2, math.float4(0f));
			x3 -= float11 * (math.step(0f, x3) - 0.5f);
			x4 -= float11 * (math.step(0f, x4) - 0.5f);
			float4 x5 = float10 * (1f / 7f);
			float4 x6 = math.frac(math.floor(x5) * (1f / 7f)) - 0.5f;
			x5 = math.frac(x5);
			float4 y3 = math.float4(0.5f) - math.abs(x5) - math.abs(x6);
			float4 float12 = math.step(y3, math.float4(0f));
			x5 -= float12 * (math.step(0f, x5) - 0.5f);
			x6 -= float12 * (math.step(0f, x6) - 0.5f);
			float3 float13 = math.float3(x3.x, x4.x, y2.x);
			float3 float14 = math.float3(x3.y, x4.y, y2.y);
			float3 float15 = math.float3(x3.z, x4.z, y2.z);
			float3 float16 = math.float3(x3.w, x4.w, y2.w);
			float3 float17 = math.float3(x5.x, x6.x, y3.x);
			float3 float18 = math.float3(x5.y, x6.y, y3.y);
			float3 float19 = math.float3(x5.z, x6.z, y3.z);
			float3 float20 = math.float3(x5.w, x6.w, y3.w);
			float4 float21 = taylorInvSqrt(math.float4(math.dot(float13, float13), math.dot(float15, float15), math.dot(float14, float14), math.dot(float16, float16)));
			float13 *= float21.x;
			float15 *= float21.y;
			float14 *= float21.z;
			float16 *= float21.w;
			float4 float22 = taylorInvSqrt(math.float4(math.dot(float17, float17), math.dot(float19, float19), math.dot(float18, float18), math.dot(float20, float20)));
			float17 *= float22.x;
			float19 *= float22.y;
			float18 *= float22.z;
			float20 *= float22.w;
			float x7 = math.dot(float13, float6);
			float y4 = math.dot(float14, math.float3(y.x, float6.yz));
			float z = math.dot(float15, math.float3(float6.x, y.y, float6.z));
			float w = math.dot(float16, math.float3(y.xy, float6.z));
			float x8 = math.dot(float17, math.float3(float6.xy, y.z));
			float y5 = math.dot(float18, math.float3(y.x, float6.y, y.z));
			float z2 = math.dot(float19, math.float3(float6.x, y.yz));
			float w2 = math.dot(float20, y);
			float3 float23 = fade(float6);
			float4 float24 = math.lerp(math.float4(x7, y4, z, w), math.float4(x8, y5, z2, w2), float23.z);
			float2 float25 = math.lerp(float24.xy, float24.zw, float23.y);
			float num = math.lerp(float25.x, float25.y, float23.x);
			return 2.2f * num;
		}

		public static float pnoise(float3 P, float3 rep)
		{
			float3 float5 = math.fmod(math.floor(P), rep);
			float3 x = math.fmod(float5 + math.float3(1f), rep);
			float5 = mod289(float5);
			x = mod289(x);
			float3 float6 = math.frac(P);
			float3 y = float6 - math.float3(1f);
			float4 x2 = math.float4(float5.x, x.x, float5.x, x.x);
			float4 float7 = math.float4(float5.yy, x.yy);
			float4 zzzz = float5.zzzz;
			float4 zzzz2 = x.zzzz;
			float4 float8 = permute(permute(x2) + float7);
			float4 float9 = permute(float8 + zzzz);
			float4 float10 = permute(float8 + zzzz2);
			float4 x3 = float9 * (1f / 7f);
			float4 x4 = math.frac(math.floor(x3) * (1f / 7f)) - 0.5f;
			x3 = math.frac(x3);
			float4 y2 = math.float4(0.5f) - math.abs(x3) - math.abs(x4);
			float4 float11 = math.step(y2, math.float4(0f));
			x3 -= float11 * (math.step(0f, x3) - 0.5f);
			x4 -= float11 * (math.step(0f, x4) - 0.5f);
			float4 x5 = float10 * (1f / 7f);
			float4 x6 = math.frac(math.floor(x5) * (1f / 7f)) - 0.5f;
			x5 = math.frac(x5);
			float4 y3 = math.float4(0.5f) - math.abs(x5) - math.abs(x6);
			float4 float12 = math.step(y3, math.float4(0f));
			x5 -= float12 * (math.step(0f, x5) - 0.5f);
			x6 -= float12 * (math.step(0f, x6) - 0.5f);
			float3 float13 = math.float3(x3.x, x4.x, y2.x);
			float3 float14 = math.float3(x3.y, x4.y, y2.y);
			float3 float15 = math.float3(x3.z, x4.z, y2.z);
			float3 float16 = math.float3(x3.w, x4.w, y2.w);
			float3 float17 = math.float3(x5.x, x6.x, y3.x);
			float3 float18 = math.float3(x5.y, x6.y, y3.y);
			float3 float19 = math.float3(x5.z, x6.z, y3.z);
			float3 float20 = math.float3(x5.w, x6.w, y3.w);
			float4 float21 = taylorInvSqrt(math.float4(math.dot(float13, float13), math.dot(float15, float15), math.dot(float14, float14), math.dot(float16, float16)));
			float13 *= float21.x;
			float15 *= float21.y;
			float14 *= float21.z;
			float16 *= float21.w;
			float4 float22 = taylorInvSqrt(math.float4(math.dot(float17, float17), math.dot(float19, float19), math.dot(float18, float18), math.dot(float20, float20)));
			float17 *= float22.x;
			float19 *= float22.y;
			float18 *= float22.z;
			float20 *= float22.w;
			float x7 = math.dot(float13, float6);
			float y4 = math.dot(float14, math.float3(y.x, float6.yz));
			float z = math.dot(float15, math.float3(float6.x, y.y, float6.z));
			float w = math.dot(float16, math.float3(y.xy, float6.z));
			float x8 = math.dot(float17, math.float3(float6.xy, y.z));
			float y5 = math.dot(float18, math.float3(y.x, float6.y, y.z));
			float z2 = math.dot(float19, math.float3(float6.x, y.yz));
			float w2 = math.dot(float20, y);
			float3 float23 = fade(float6);
			float4 float24 = math.lerp(math.float4(x7, y4, z, w), math.float4(x8, y5, z2, w2), float23.z);
			float2 float25 = math.lerp(float24.xy, float24.zw, float23.y);
			float num = math.lerp(float25.x, float25.y, float23.x);
			return 2.2f * num;
		}

		public static float cnoise(float4 P)
		{
			float4 float5 = math.floor(P);
			float4 x = float5 + 1f;
			float5 = mod289(float5);
			x = mod289(x);
			float4 float6 = math.frac(P);
			float4 y = float6 - 1f;
			float4 x2 = math.float4(float5.x, x.x, float5.x, x.x);
			float4 float7 = math.float4(float5.yy, x.yy);
			float4 float8 = math.float4(float5.zzzz);
			float4 float9 = math.float4(x.zzzz);
			float4 float10 = math.float4(float5.wwww);
			float4 float11 = math.float4(x.wwww);
			float4 float12 = permute(permute(x2) + float7);
			float4 float13 = permute(float12 + float8);
			float4 float14 = permute(float12 + float9);
			float4 float15 = permute(float13 + float10);
			float4 float16 = permute(float13 + float11);
			float4 float17 = permute(float14 + float10);
			float4 float18 = permute(float14 + float11);
			float4 x3 = float15 * (1f / 7f);
			float4 x4 = math.floor(x3) * (1f / 7f);
			float4 x5 = math.floor(x4) * (1f / 6f);
			x3 = math.frac(x3) - 0.5f;
			x4 = math.frac(x4) - 0.5f;
			x5 = math.frac(x5) - 0.5f;
			float4 y2 = math.float4(0.75f) - math.abs(x3) - math.abs(x4) - math.abs(x5);
			float4 float19 = math.step(y2, math.float4(0f));
			x3 -= float19 * (math.step(0f, x3) - 0.5f);
			x4 -= float19 * (math.step(0f, x4) - 0.5f);
			float4 x6 = float16 * (1f / 7f);
			float4 x7 = math.floor(x6) * (1f / 7f);
			float4 x8 = math.floor(x7) * (1f / 6f);
			x6 = math.frac(x6) - 0.5f;
			x7 = math.frac(x7) - 0.5f;
			x8 = math.frac(x8) - 0.5f;
			float4 y3 = math.float4(0.75f) - math.abs(x6) - math.abs(x7) - math.abs(x8);
			float4 float20 = math.step(y3, math.float4(0f));
			x6 -= float20 * (math.step(0f, x6) - 0.5f);
			x7 -= float20 * (math.step(0f, x7) - 0.5f);
			float4 x9 = float17 * (1f / 7f);
			float4 x10 = math.floor(x9) * (1f / 7f);
			float4 x11 = math.floor(x10) * (1f / 6f);
			x9 = math.frac(x9) - 0.5f;
			x10 = math.frac(x10) - 0.5f;
			x11 = math.frac(x11) - 0.5f;
			float4 y4 = math.float4(0.75f) - math.abs(x9) - math.abs(x10) - math.abs(x11);
			float4 float21 = math.step(y4, math.float4(0f));
			x9 -= float21 * (math.step(0f, x9) - 0.5f);
			x10 -= float21 * (math.step(0f, x10) - 0.5f);
			float4 x12 = float18 * (1f / 7f);
			float4 x13 = math.floor(x12) * (1f / 7f);
			float4 x14 = math.floor(x13) * (1f / 6f);
			x12 = math.frac(x12) - 0.5f;
			x13 = math.frac(x13) - 0.5f;
			x14 = math.frac(x14) - 0.5f;
			float4 y5 = math.float4(0.75f) - math.abs(x12) - math.abs(x13) - math.abs(x14);
			float4 float22 = math.step(y5, math.float4(0f));
			x12 -= float22 * (math.step(0f, x12) - 0.5f);
			x13 -= float22 * (math.step(0f, x13) - 0.5f);
			float4 float23 = math.float4(x3.x, x4.x, x5.x, y2.x);
			float4 float24 = math.float4(x3.y, x4.y, x5.y, y2.y);
			float4 float25 = math.float4(x3.z, x4.z, x5.z, y2.z);
			float4 float26 = math.float4(x3.w, x4.w, x5.w, y2.w);
			float4 float27 = math.float4(x9.x, x10.x, x11.x, y4.x);
			float4 float28 = math.float4(x9.y, x10.y, x11.y, y4.y);
			float4 float29 = math.float4(x9.z, x10.z, x11.z, y4.z);
			float4 float30 = math.float4(x9.w, x10.w, x11.w, y4.w);
			float4 float31 = math.float4(x6.x, x7.x, x8.x, y3.x);
			float4 float32 = math.float4(x6.y, x7.y, x8.y, y3.y);
			float4 float33 = math.float4(x6.z, x7.z, x8.z, y3.z);
			float4 float34 = math.float4(x6.w, x7.w, x8.w, y3.w);
			float4 float35 = math.float4(x12.x, x13.x, x14.x, y5.x);
			float4 float36 = math.float4(x12.y, x13.y, x14.y, y5.y);
			float4 float37 = math.float4(x12.z, x13.z, x14.z, y5.z);
			float4 float38 = math.float4(x12.w, x13.w, x14.w, y5.w);
			float4 float39 = taylorInvSqrt(math.float4(math.dot(float23, float23), math.dot(float25, float25), math.dot(float24, float24), math.dot(float26, float26)));
			float23 *= float39.x;
			float25 *= float39.y;
			float24 *= float39.z;
			float26 *= float39.w;
			float4 float40 = taylorInvSqrt(math.float4(math.dot(float31, float31), math.dot(float33, float33), math.dot(float32, float32), math.dot(float34, float34)));
			float4 x15 = float31 * float40.x;
			float33 *= float40.y;
			float32 *= float40.z;
			float34 *= float40.w;
			float4 float41 = taylorInvSqrt(math.float4(math.dot(float27, float27), math.dot(float29, float29), math.dot(float28, float28), math.dot(float30, float30)));
			float27 *= float41.x;
			float29 *= float41.y;
			float28 *= float41.z;
			float30 *= float41.w;
			float4 float42 = taylorInvSqrt(math.float4(math.dot(float35, float35), math.dot(float37, float37), math.dot(float36, float36), math.dot(float38, float38)));
			float35 *= float42.x;
			float37 *= float42.y;
			float36 *= float42.z;
			float38 *= float42.w;
			float x16 = math.dot(float23, float6);
			float y6 = math.dot(float24, math.float4(y.x, float6.yzw));
			float z = math.dot(float25, math.float4(float6.x, y.y, float6.zw));
			float w = math.dot(float26, math.float4(y.xy, float6.zw));
			float x17 = math.dot(float27, math.float4(float6.xy, y.z, float6.w));
			float y7 = math.dot(float28, math.float4(y.x, float6.y, y.z, float6.w));
			float z2 = math.dot(float29, math.float4(float6.x, y.yz, float6.w));
			float w2 = math.dot(float30, math.float4(y.xyz, float6.w));
			float x18 = math.dot(x15, math.float4(float6.xyz, y.w));
			float y8 = math.dot(float32, math.float4(y.x, float6.yz, y.w));
			float z3 = math.dot(float33, math.float4(float6.x, y.y, float6.z, y.w));
			float w3 = math.dot(float34, math.float4(y.xy, float6.z, y.w));
			float x19 = math.dot(float35, math.float4(float6.xy, y.zw));
			float y9 = math.dot(float36, math.float4(y.x, float6.y, y.zw));
			float z4 = math.dot(float37, math.float4(float6.x, y.yzw));
			float w4 = math.dot(float38, y);
			float4 float43 = fade(float6);
			float4 x20 = math.lerp(math.float4(x16, y6, z, w), math.float4(x18, y8, z3, w3), float43.w);
			float4 y10 = math.lerp(math.float4(x17, y7, z2, w2), math.float4(x19, y9, z4, w4), float43.w);
			float4 float44 = math.lerp(x20, y10, float43.z);
			float2 float45 = math.lerp(float44.xy, float44.zw, float43.y);
			float num = math.lerp(float45.x, float45.y, float43.x);
			return 2.2f * num;
		}

		public static float pnoise(float4 P, float4 rep)
		{
			float4 float5 = math.fmod(math.floor(P), rep);
			float4 x = math.fmod(float5 + 1f, rep);
			float5 = mod289(float5);
			x = mod289(x);
			float4 float6 = math.frac(P);
			float4 y = float6 - 1f;
			float4 x2 = math.float4(float5.x, x.x, float5.x, x.x);
			float4 float7 = math.float4(float5.yy, x.yy);
			float4 float8 = math.float4(float5.zzzz);
			float4 float9 = math.float4(x.zzzz);
			float4 float10 = math.float4(float5.wwww);
			float4 float11 = math.float4(x.wwww);
			float4 float12 = permute(permute(x2) + float7);
			float4 float13 = permute(float12 + float8);
			float4 float14 = permute(float12 + float9);
			float4 float15 = permute(float13 + float10);
			float4 float16 = permute(float13 + float11);
			float4 float17 = permute(float14 + float10);
			float4 float18 = permute(float14 + float11);
			float4 x3 = float15 * (1f / 7f);
			float4 x4 = math.floor(x3) * (1f / 7f);
			float4 x5 = math.floor(x4) * (1f / 6f);
			x3 = math.frac(x3) - 0.5f;
			x4 = math.frac(x4) - 0.5f;
			x5 = math.frac(x5) - 0.5f;
			float4 y2 = math.float4(0.75f) - math.abs(x3) - math.abs(x4) - math.abs(x5);
			float4 float19 = math.step(y2, math.float4(0f));
			x3 -= float19 * (math.step(0f, x3) - 0.5f);
			x4 -= float19 * (math.step(0f, x4) - 0.5f);
			float4 x6 = float16 * (1f / 7f);
			float4 x7 = math.floor(x6) * (1f / 7f);
			float4 x8 = math.floor(x7) * (1f / 6f);
			x6 = math.frac(x6) - 0.5f;
			x7 = math.frac(x7) - 0.5f;
			x8 = math.frac(x8) - 0.5f;
			float4 y3 = math.float4(0.75f) - math.abs(x6) - math.abs(x7) - math.abs(x8);
			float4 float20 = math.step(y3, math.float4(0f));
			x6 -= float20 * (math.step(0f, x6) - 0.5f);
			x7 -= float20 * (math.step(0f, x7) - 0.5f);
			float4 x9 = float17 * (1f / 7f);
			float4 x10 = math.floor(x9) * (1f / 7f);
			float4 x11 = math.floor(x10) * (1f / 6f);
			x9 = math.frac(x9) - 0.5f;
			x10 = math.frac(x10) - 0.5f;
			x11 = math.frac(x11) - 0.5f;
			float4 y4 = math.float4(0.75f) - math.abs(x9) - math.abs(x10) - math.abs(x11);
			float4 float21 = math.step(y4, math.float4(0f));
			x9 -= float21 * (math.step(0f, x9) - 0.5f);
			x10 -= float21 * (math.step(0f, x10) - 0.5f);
			float4 x12 = float18 * (1f / 7f);
			float4 x13 = math.floor(x12) * (1f / 7f);
			float4 x14 = math.floor(x13) * (1f / 6f);
			x12 = math.frac(x12) - 0.5f;
			x13 = math.frac(x13) - 0.5f;
			x14 = math.frac(x14) - 0.5f;
			float4 y5 = math.float4(0.75f) - math.abs(x12) - math.abs(x13) - math.abs(x14);
			float4 float22 = math.step(y5, math.float4(0f));
			x12 -= float22 * (math.step(0f, x12) - 0.5f);
			x13 -= float22 * (math.step(0f, x13) - 0.5f);
			float4 float23 = math.float4(x3.x, x4.x, x5.x, y2.x);
			float4 float24 = math.float4(x3.y, x4.y, x5.y, y2.y);
			float4 float25 = math.float4(x3.z, x4.z, x5.z, y2.z);
			float4 float26 = math.float4(x3.w, x4.w, x5.w, y2.w);
			float4 float27 = math.float4(x9.x, x10.x, x11.x, y4.x);
			float4 float28 = math.float4(x9.y, x10.y, x11.y, y4.y);
			float4 float29 = math.float4(x9.z, x10.z, x11.z, y4.z);
			float4 float30 = math.float4(x9.w, x10.w, x11.w, y4.w);
			float4 float31 = math.float4(x6.x, x7.x, x8.x, y3.x);
			float4 float32 = math.float4(x6.y, x7.y, x8.y, y3.y);
			float4 float33 = math.float4(x6.z, x7.z, x8.z, y3.z);
			float4 float34 = math.float4(x6.w, x7.w, x8.w, y3.w);
			float4 float35 = math.float4(x12.x, x13.x, x14.x, y5.x);
			float4 float36 = math.float4(x12.y, x13.y, x14.y, y5.y);
			float4 float37 = math.float4(x12.z, x13.z, x14.z, y5.z);
			float4 float38 = math.float4(x12.w, x13.w, x14.w, y5.w);
			float4 float39 = taylorInvSqrt(math.float4(math.dot(float23, float23), math.dot(float25, float25), math.dot(float24, float24), math.dot(float26, float26)));
			float23 *= float39.x;
			float25 *= float39.y;
			float24 *= float39.z;
			float26 *= float39.w;
			float4 float40 = taylorInvSqrt(math.float4(math.dot(float31, float31), math.dot(float33, float33), math.dot(float32, float32), math.dot(float34, float34)));
			float4 x15 = float31 * float40.x;
			float33 *= float40.y;
			float32 *= float40.z;
			float34 *= float40.w;
			float4 float41 = taylorInvSqrt(math.float4(math.dot(float27, float27), math.dot(float29, float29), math.dot(float28, float28), math.dot(float30, float30)));
			float27 *= float41.x;
			float29 *= float41.y;
			float28 *= float41.z;
			float30 *= float41.w;
			float4 float42 = taylorInvSqrt(math.float4(math.dot(float35, float35), math.dot(float37, float37), math.dot(float36, float36), math.dot(float38, float38)));
			float35 *= float42.x;
			float37 *= float42.y;
			float36 *= float42.z;
			float38 *= float42.w;
			float x16 = math.dot(float23, float6);
			float y6 = math.dot(float24, math.float4(y.x, float6.yzw));
			float z = math.dot(float25, math.float4(float6.x, y.y, float6.zw));
			float w = math.dot(float26, math.float4(y.xy, float6.zw));
			float x17 = math.dot(float27, math.float4(float6.xy, y.z, float6.w));
			float y7 = math.dot(float28, math.float4(y.x, float6.y, y.z, float6.w));
			float z2 = math.dot(float29, math.float4(float6.x, y.yz, float6.w));
			float w2 = math.dot(float30, math.float4(y.xyz, float6.w));
			float x18 = math.dot(x15, math.float4(float6.xyz, y.w));
			float y8 = math.dot(float32, math.float4(y.x, float6.yz, y.w));
			float z3 = math.dot(float33, math.float4(float6.x, y.y, float6.z, y.w));
			float w3 = math.dot(float34, math.float4(y.xy, float6.z, y.w));
			float x19 = math.dot(float35, math.float4(float6.xy, y.zw));
			float y9 = math.dot(float36, math.float4(y.x, float6.y, y.zw));
			float z4 = math.dot(float37, math.float4(float6.x, y.yzw));
			float w4 = math.dot(float38, y);
			float4 float43 = fade(float6);
			float4 x20 = math.lerp(math.float4(x16, y6, z, w), math.float4(x18, y8, z3, w3), float43.w);
			float4 y10 = math.lerp(math.float4(x17, y7, z2, w2), math.float4(x19, y9, z4, w4), float43.w);
			float4 float44 = math.lerp(x20, y10, float43.z);
			float2 float45 = math.lerp(float44.xy, float44.zw, float43.y);
			float num = math.lerp(float45.x, float45.y, float43.x);
			return 2.2f * num;
		}

		private static float mod289(float x)
		{
			return x - math.floor(x * 0.0034602077f) * 289f;
		}

		private static float2 mod289(float2 x)
		{
			return x - math.floor(x * 0.0034602077f) * 289f;
		}

		private static float3 mod289(float3 x)
		{
			return x - math.floor(x * 0.0034602077f) * 289f;
		}

		private static float4 mod289(float4 x)
		{
			return x - math.floor(x * 0.0034602077f) * 289f;
		}

		private static float3 mod7(float3 x)
		{
			return x - math.floor(x * (1f / 7f)) * 7f;
		}

		private static float4 mod7(float4 x)
		{
			return x - math.floor(x * (1f / 7f)) * 7f;
		}

		private static float permute(float x)
		{
			return mod289((34f * x + 1f) * x);
		}

		private static float3 permute(float3 x)
		{
			return mod289((34f * x + 1f) * x);
		}

		private static float4 permute(float4 x)
		{
			return mod289((34f * x + 1f) * x);
		}

		private static float taylorInvSqrt(float r)
		{
			return 1.7928429f - 0.85373473f * r;
		}

		private static float4 taylorInvSqrt(float4 r)
		{
			return 1.7928429f - 0.85373473f * r;
		}

		private static float2 fade(float2 t)
		{
			return t * t * t * (t * (t * 6f - 15f) + 10f);
		}

		private static float3 fade(float3 t)
		{
			return t * t * t * (t * (t * 6f - 15f) + 10f);
		}

		private static float4 fade(float4 t)
		{
			return t * t * t * (t * (t * 6f - 15f) + 10f);
		}

		private static float4 grad4(float j, float4 ip)
		{
			float4 float5 = math.float4(1f, 1f, 1f, -1f);
			float3 float6 = math.floor(math.frac(math.float3(j) * ip.xyz) * 7f) * ip.z - 1f;
			float w = 1.5f - math.dot(math.abs(float6), float5.xyz);
			float4 float7 = math.float4(float6, w);
			float4 float8 = math.float4(float7 < 0f);
			float7.xyz += (float8.xyz * 2f - 1f) * float8.www;
			return float7;
		}

		private static float2 rgrad2(float2 p, float rot)
		{
			float x = permute(permute(p.x) + p.y) * (1f / 41f) + rot;
			x = math.frac(x) * (MathF.PI * 2f);
			return math.float2(math.cos(x), math.sin(x));
		}

		public static float snoise(float2 v)
		{
			float4 float5 = math.float4(0.21132487f, 0.36602542f, -0.57735026f, 1f / 41f);
			float2 float6 = math.floor(v + math.dot(v, float5.yy));
			float2 float7 = v - float6 + math.dot(float6, float5.xx);
			float2 float8 = ((float7.x > float7.y) ? math.float2(1f, 0f) : math.float2(0f, 1f));
			float4 float9 = float7.xyxy + float5.xxzz;
			float9.xy -= float8;
			float6 = mod289(float6);
			float3 float10 = permute(permute(float6.y + math.float3(0f, float8.y, 1f)) + float6.x + math.float3(0f, float8.x, 1f));
			float3 float11 = math.max(0.5f - math.float3(math.dot(float7, float7), math.dot(float9.xy, float9.xy), math.dot(float9.zw, float9.zw)), 0f);
			float11 *= float11;
			float11 *= float11;
			float3 float12 = 2f * math.frac(float10 * float5.www) - 1f;
			float3 float13 = math.abs(float12) - 0.5f;
			float3 float14 = math.floor(float12 + 0.5f);
			float3 float15 = float12 - float14;
			float11 *= 1.7928429f - 0.85373473f * (float15 * float15 + float13 * float13);
			float x = float15.x * float7.x + float13.x * float7.y;
			float2 yz = float15.yz * float9.xz + float13.yz * float9.yw;
			float3 y = math.float3(x, yz);
			return 130f * math.dot(float11, y);
		}

		public static float snoise(float3 v)
		{
			float2 float5 = math.float2(1f / 6f, 1f / 3f);
			float4 float6 = math.float4(0f, 0.5f, 1f, 2f);
			float3 float7 = math.floor(v + math.dot(v, float5.yyy));
			float3 float8 = v - float7 + math.dot(float7, float5.xxx);
			float3 float9 = math.step(float8.yzx, float8.xyz);
			float3 float10 = 1f - float9;
			float3 float11 = math.min(float9.xyz, float10.zxy);
			float3 float12 = math.max(float9.xyz, float10.zxy);
			float3 float13 = float8 - float11 + float5.xxx;
			float3 float14 = float8 - float12 + float5.yyy;
			float3 float15 = float8 - float6.yyy;
			float7 = mod289(float7);
			float4 float16 = permute(permute(permute(float7.z + math.float4(0f, float11.z, float12.z, 1f)) + float7.y + math.float4(0f, float11.y, float12.y, 1f)) + float7.x + math.float4(0f, float11.x, float12.x, 1f));
			float3 float17 = 1f / 7f * float6.wyz - float6.xzx;
			float4 float18 = float16 - 49f * math.floor(float16 * float17.z * float17.z);
			float4 float19 = math.floor(float18 * float17.z);
			float4 float20 = math.floor(float18 - 7f * float19);
			float4 x = float19 * float17.x + float17.yyyy;
			float4 x2 = float20 * float17.x + float17.yyyy;
			float4 y = 1f - math.abs(x) - math.abs(x2);
			float4 x3 = math.float4(x.xy, x2.xy);
			float4 x4 = math.float4(x.zw, x2.zw);
			float4 float21 = math.floor(x3) * 2f + 1f;
			float4 float22 = math.floor(x4) * 2f + 1f;
			float4 float23 = -math.step(y, math.float4(0f));
			float4 float24 = x3.xzyw + float21.xzyw * float23.xxyy;
			float4 float25 = x4.xzyw + float22.xzyw * float23.zzww;
			float3 float26 = math.float3(float24.xy, y.x);
			float3 float27 = math.float3(float24.zw, y.y);
			float3 float28 = math.float3(float25.xy, y.z);
			float3 float29 = math.float3(float25.zw, y.w);
			float4 float30 = taylorInvSqrt(math.float4(math.dot(float26, float26), math.dot(float27, float27), math.dot(float28, float28), math.dot(float29, float29)));
			float26 *= float30.x;
			float27 *= float30.y;
			float28 *= float30.z;
			float29 *= float30.w;
			float4 float31 = math.max(0.6f - math.float4(math.dot(float8, float8), math.dot(float13, float13), math.dot(float14, float14), math.dot(float15, float15)), 0f);
			float31 *= float31;
			return 42f * math.dot(float31 * float31, math.float4(math.dot(float26, float8), math.dot(float27, float13), math.dot(float28, float14), math.dot(float29, float15)));
		}

		public static float snoise(float3 v, out float3 gradient)
		{
			float2 float5 = math.float2(1f / 6f, 1f / 3f);
			float4 float6 = math.float4(0f, 0.5f, 1f, 2f);
			float3 float7 = math.floor(v + math.dot(v, float5.yyy));
			float3 float8 = v - float7 + math.dot(float7, float5.xxx);
			float3 float9 = math.step(float8.yzx, float8.xyz);
			float3 float10 = 1f - float9;
			float3 float11 = math.min(float9.xyz, float10.zxy);
			float3 float12 = math.max(float9.xyz, float10.zxy);
			float3 float13 = float8 - float11 + float5.xxx;
			float3 float14 = float8 - float12 + float5.yyy;
			float3 float15 = float8 - float6.yyy;
			float7 = mod289(float7);
			float4 float16 = permute(permute(permute(float7.z + math.float4(0f, float11.z, float12.z, 1f)) + float7.y + math.float4(0f, float11.y, float12.y, 1f)) + float7.x + math.float4(0f, float11.x, float12.x, 1f));
			float3 float17 = 1f / 7f * float6.wyz - float6.xzx;
			float4 float18 = float16 - 49f * math.floor(float16 * float17.z * float17.z);
			float4 float19 = math.floor(float18 * float17.z);
			float4 float20 = math.floor(float18 - 7f * float19);
			float4 x = float19 * float17.x + float17.yyyy;
			float4 x2 = float20 * float17.x + float17.yyyy;
			float4 y = 1f - math.abs(x) - math.abs(x2);
			float4 x3 = math.float4(x.xy, x2.xy);
			float4 x4 = math.float4(x.zw, x2.zw);
			float4 float21 = math.floor(x3) * 2f + 1f;
			float4 float22 = math.floor(x4) * 2f + 1f;
			float4 float23 = -math.step(y, math.float4(0f));
			float4 float24 = x3.xzyw + float21.xzyw * float23.xxyy;
			float4 float25 = x4.xzyw + float22.xzyw * float23.zzww;
			float3 float26 = math.float3(float24.xy, y.x);
			float3 float27 = math.float3(float24.zw, y.y);
			float3 float28 = math.float3(float25.xy, y.z);
			float3 float29 = math.float3(float25.zw, y.w);
			float4 float30 = taylorInvSqrt(math.float4(math.dot(float26, float26), math.dot(float27, float27), math.dot(float28, float28), math.dot(float29, float29)));
			float26 *= float30.x;
			float27 *= float30.y;
			float28 *= float30.z;
			float29 *= float30.w;
			float4 float31 = math.max(0.6f - math.float4(math.dot(float8, float8), math.dot(float13, float13), math.dot(float14, float14), math.dot(float15, float15)), 0f);
			float4 float32 = float31 * float31;
			float4 x5 = float32 * float32;
			float4 float33 = math.float4(math.dot(float26, float8), math.dot(float27, float13), math.dot(float28, float14), math.dot(float29, float15));
			float4 float34 = float32 * float31 * float33;
			gradient = -8f * (float34.x * float8 + float34.y * float13 + float34.z * float14 + float34.w * float15);
			gradient += x5.x * float26 + x5.y * float27 + x5.z * float28 + x5.w * float29;
			gradient *= 42f;
			return 42f * math.dot(x5, float33);
		}

		public static float snoise(float4 v)
		{
			float4 float5 = math.float4(0.1381966f, 0.2763932f, 0.4145898f, -0.4472136f);
			float4 float6 = math.floor(v + math.dot(v, math.float4(0.309017f)));
			float4 float7 = v - float6 + math.dot(float6, float5.xxxx);
			float4 float8 = math.float4(0f);
			float3 float9 = math.step(float7.yzw, float7.xxx);
			float3 float10 = math.step(float7.zww, float7.yyz);
			float8.x = float9.x + float9.y + float9.z;
			float8.yzw = 1f - float9;
			float8.y += float10.x + float10.y;
			float8.zw += 1f - float10.xy;
			float8.z += float10.z;
			float8.w += 1f - float10.z;
			float4 float11 = math.clamp(float8, 0f, 1f);
			float4 float12 = math.clamp(float8 - 1f, 0f, 1f);
			float4 float13 = math.clamp(float8 - 2f, 0f, 1f);
			float4 float14 = float7 - float13 + float5.xxxx;
			float4 float15 = float7 - float12 + float5.yyyy;
			float4 float16 = float7 - float11 + float5.zzzz;
			float4 float17 = float7 + float5.wwww;
			float6 = mod289(float6);
			float j = permute(permute(permute(permute(float6.w) + float6.z) + float6.y) + float6.x);
			float4 float18 = permute(permute(permute(permute(float6.w + math.float4(float13.w, float12.w, float11.w, 1f)) + float6.z + math.float4(float13.z, float12.z, float11.z, 1f)) + float6.y + math.float4(float13.y, float12.y, float11.y, 1f)) + float6.x + math.float4(float13.x, float12.x, float11.x, 1f));
			float4 ip = math.float4(0.0034013605f, 1f / 49f, 1f / 7f, 0f);
			float4 float19 = grad4(j, ip);
			float4 float20 = grad4(float18.x, ip);
			float4 float21 = grad4(float18.y, ip);
			float4 float22 = grad4(float18.z, ip);
			float4 float23 = grad4(float18.w, ip);
			float4 float24 = taylorInvSqrt(math.float4(math.dot(float19, float19), math.dot(float20, float20), math.dot(float21, float21), math.dot(float22, float22)));
			float19 *= float24.x;
			float20 *= float24.y;
			float21 *= float24.z;
			float22 *= float24.w;
			float23 *= taylorInvSqrt(math.dot(float23, float23));
			float3 float25 = math.max(0.6f - math.float3(math.dot(float7, float7), math.dot(float14, float14), math.dot(float15, float15)), 0f);
			float2 float26 = math.max(0.6f - math.float2(math.dot(float16, float16), math.dot(float17, float17)), 0f);
			float25 *= float25;
			float26 *= float26;
			return 49f * (math.dot(float25 * float25, math.float3(math.dot(float19, float7), math.dot(float20, float14), math.dot(float21, float15))) + math.dot(float26 * float26, math.float2(math.dot(float22, float16), math.dot(float23, float17))));
		}

		public static float3 psrdnoise(float2 pos, float2 per, float rot)
		{
			pos.y += 0.01f;
			float2 x = math.float2(pos.x + pos.y * 0.5f, pos.y);
			float2 float5 = math.floor(x);
			float2 float6 = math.frac(x);
			float2 float7 = ((float6.x > float6.y) ? math.float2(1f, 0f) : math.float2(0f, 1f));
			float2 float8 = math.float2(float5.x - float5.y * 0.5f, float5.y);
			float2 float9 = math.float2(float8.x + float7.x - float7.y * 0.5f, float8.y + float7.y);
			float2 float10 = math.float2(float8.x + 0.5f, float8.y + 1f);
			float2 float11 = pos - float8;
			float2 float12 = pos - float9;
			float2 float13 = pos - float10;
			float3 float14 = math.fmod(math.float3(float8.x, float9.x, float10.x), per.x);
			float3 float15 = math.fmod(math.float3(float8.y, float9.y, float10.y), per.y);
			float3 float16 = float14 + 0.5f * float15;
			float3 float17 = float15;
			float2 float18 = rgrad2(math.float2(float16.x, float17.x), rot);
			float2 float19 = rgrad2(math.float2(float16.y, float17.y), rot);
			float2 float20 = rgrad2(math.float2(float16.z, float17.z), rot);
			float3 y = math.float3(math.dot(float18, float11), math.dot(float19, float12), math.dot(float20, float13));
			float3 float21 = 0.8f - math.float3(math.dot(float11, float11), math.dot(float12, float12), math.dot(float13, float13));
			float3 float22 = -2f * math.float3(float11.x, float12.x, float13.x);
			float3 float23 = -2f * math.float3(float11.y, float12.y, float13.y);
			if (float21.x < 0f)
			{
				float22.x = 0f;
				float23.x = 0f;
				float21.x = 0f;
			}
			if (float21.y < 0f)
			{
				float22.y = 0f;
				float23.y = 0f;
				float21.y = 0f;
			}
			if (float21.z < 0f)
			{
				float22.z = 0f;
				float23.z = 0f;
				float21.z = 0f;
			}
			float3 float24 = float21 * float21;
			float3 x2 = float24 * float24;
			float3 float25 = float24 * float21;
			float x3 = math.dot(x2, y);
			float2 float26 = math.float2(float22.x, float23.x) * 4f * float25.x;
			float2 float27 = x2.x * float18 + float26 * y.x;
			float2 float28 = math.float2(float22.y, float23.y) * 4f * float25.y;
			float2 float29 = x2.y * float19 + float28 * y.y;
			float2 float30 = math.float2(float22.z, float23.z) * 4f * float25.z;
			float2 float31 = x2.z * float20 + float30 * y.z;
			return 11f * math.float3(x3, float27 + float29 + float31);
		}

		public static float3 psrdnoise(float2 pos, float2 per)
		{
			return psrdnoise(pos, per, 0f);
		}

		public static float psrnoise(float2 pos, float2 per, float rot)
		{
			pos.y += 0.001f;
			float2 x = math.float2(pos.x + pos.y * 0.5f, pos.y);
			float2 float5 = math.floor(x);
			float2 float6 = math.frac(x);
			float2 float7 = ((float6.x > float6.y) ? math.float2(1f, 0f) : math.float2(0f, 1f));
			float2 float8 = math.float2(float5.x - float5.y * 0.5f, float5.y);
			float2 float9 = math.float2(float8.x + float7.x - float7.y * 0.5f, float8.y + float7.y);
			float2 float10 = math.float2(float8.x + 0.5f, float8.y + 1f);
			float2 float11 = pos - float8;
			float2 float12 = pos - float9;
			float2 float13 = pos - float10;
			float3 float14 = math.fmod(math.float3(float8.x, float9.x, float10.x), per.x);
			float3 float15 = math.fmod(math.float3(float8.y, float9.y, float10.y), per.y);
			float3 float16 = float14 + 0.5f * float15;
			float3 float17 = float15;
			float2 x2 = rgrad2(math.float2(float16.x, float17.x), rot);
			float2 x3 = rgrad2(math.float2(float16.y, float17.y), rot);
			float2 x4 = rgrad2(math.float2(float16.z, float17.z), rot);
			float3 y = math.float3(math.dot(x2, float11), math.dot(x3, float12), math.dot(x4, float13));
			float3 float18 = math.max(0.8f - math.float3(math.dot(float11, float11), math.dot(float12, float12), math.dot(float13, float13)), 0f);
			float3 float19 = float18 * float18;
			float num = math.dot(float19 * float19, y);
			return 11f * num;
		}

		public static float psrnoise(float2 pos, float2 per)
		{
			return psrnoise(pos, per, 0f);
		}

		public static float3 srdnoise(float2 pos, float rot)
		{
			pos.y += 0.001f;
			float2 x = math.float2(pos.x + pos.y * 0.5f, pos.y);
			float2 float5 = math.floor(x);
			float2 float6 = math.frac(x);
			float2 float7 = ((float6.x > float6.y) ? math.float2(1f, 0f) : math.float2(0f, 1f));
			float2 float8 = math.float2(float5.x - float5.y * 0.5f, float5.y);
			float2 float9 = math.float2(float8.x + float7.x - float7.y * 0.5f, float8.y + float7.y);
			float2 float10 = math.float2(float8.x + 0.5f, float8.y + 1f);
			float2 float11 = pos - float8;
			float2 float12 = pos - float9;
			float2 float13 = pos - float10;
			float3 float14 = math.float3(float8.x, float9.x, float10.x);
			float3 float15 = math.float3(float8.y, float9.y, float10.y);
			float3 x2 = float14 + 0.5f * float15;
			float3 x3 = float15;
			float3 float16 = mod289(x2);
			x3 = mod289(x3);
			float2 float17 = rgrad2(math.float2(float16.x, x3.x), rot);
			float2 float18 = rgrad2(math.float2(float16.y, x3.y), rot);
			float2 float19 = rgrad2(math.float2(float16.z, x3.z), rot);
			float3 y = math.float3(math.dot(float17, float11), math.dot(float18, float12), math.dot(float19, float13));
			float3 float20 = 0.8f - math.float3(math.dot(float11, float11), math.dot(float12, float12), math.dot(float13, float13));
			float3 float21 = -2f * math.float3(float11.x, float12.x, float13.x);
			float3 float22 = -2f * math.float3(float11.y, float12.y, float13.y);
			if (float20.x < 0f)
			{
				float21.x = 0f;
				float22.x = 0f;
				float20.x = 0f;
			}
			if (float20.y < 0f)
			{
				float21.y = 0f;
				float22.y = 0f;
				float20.y = 0f;
			}
			if (float20.z < 0f)
			{
				float21.z = 0f;
				float22.z = 0f;
				float20.z = 0f;
			}
			float3 float23 = float20 * float20;
			float3 x4 = float23 * float23;
			float3 float24 = float23 * float20;
			float x5 = math.dot(x4, y);
			float2 float25 = math.float2(float21.x, float22.x) * 4f * float24.x;
			float2 float26 = x4.x * float17 + float25 * y.x;
			float2 float27 = math.float2(float21.y, float22.y) * 4f * float24.y;
			float2 float28 = x4.y * float18 + float27 * y.y;
			float2 float29 = math.float2(float21.z, float22.z) * 4f * float24.z;
			float2 float30 = x4.z * float19 + float29 * y.z;
			return 11f * math.float3(x5, float26 + float28 + float30);
		}

		public static float3 srdnoise(float2 pos)
		{
			return srdnoise(pos, 0f);
		}

		public static float srnoise(float2 pos, float rot)
		{
			pos.y += 0.001f;
			float2 x = math.float2(pos.x + pos.y * 0.5f, pos.y);
			float2 float5 = math.floor(x);
			float2 float6 = math.frac(x);
			float2 float7 = ((float6.x > float6.y) ? math.float2(1f, 0f) : math.float2(0f, 1f));
			float2 float8 = math.float2(float5.x - float5.y * 0.5f, float5.y);
			float2 float9 = math.float2(float8.x + float7.x - float7.y * 0.5f, float8.y + float7.y);
			float2 float10 = math.float2(float8.x + 0.5f, float8.y + 1f);
			float2 float11 = pos - float8;
			float2 float12 = pos - float9;
			float2 float13 = pos - float10;
			float3 float14 = math.float3(float8.x, float9.x, float10.x);
			float3 float15 = math.float3(float8.y, float9.y, float10.y);
			float3 x2 = float14 + 0.5f * float15;
			float3 x3 = float15;
			float3 float16 = mod289(x2);
			x3 = mod289(x3);
			float2 x4 = rgrad2(math.float2(float16.x, x3.x), rot);
			float2 x5 = rgrad2(math.float2(float16.y, x3.y), rot);
			float2 x6 = rgrad2(math.float2(float16.z, x3.z), rot);
			float3 y = math.float3(math.dot(x4, float11), math.dot(x5, float12), math.dot(x6, float13));
			float3 float17 = math.max(0.8f - math.float3(math.dot(float11, float11), math.dot(float12, float12), math.dot(float13, float13)), 0f);
			float3 float18 = float17 * float17;
			float num = math.dot(float18 * float18, y);
			return 11f * num;
		}

		public static float srnoise(float2 pos)
		{
			return srnoise(pos, 0f);
		}
	}
}
