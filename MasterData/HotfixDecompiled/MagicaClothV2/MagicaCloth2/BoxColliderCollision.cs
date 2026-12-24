namespace MagicaCloth2
{
	internal static class BoxColliderCollision
	{
		private const int EdgeSearchCount = 6;

		internal static void SetupWorkData(ref ColliderManager.WorkData work, in float3 size, in float3 scale, in float3 oldpos, in quaternion oldrot, in float3 pos, in quaternion rot)
		{
			float3 c = math.max(size * math.abs(scale) * 0.5f, 0.0001f);
			float3x3 float3x5 = new float3x3(oldrot);
			float3 float5 = math.abs(float3x5.c0) * c.x + math.abs(float3x5.c1) * c.y + math.abs(float3x5.c2) * c.z;
			float3x3 float3x6 = new float3x3(rot);
			float3 float6 = math.abs(float3x6.c0) * c.x + math.abs(float3x6.c1) * c.y + math.abs(float3x6.c2) * c.z;
			AABB aabb = new AABB(oldpos - float5, oldpos + float5);
			aabb.Encapsulate(new AABB(pos - float6, pos + float6));
			work.aabb = aabb;
			work.oldPos = new float3x2(oldpos, c);
			work.nextPos = new float3x2(pos, c);
		}

		private static void ClosestFeature(in float3 lp, in float3 half, out float3 point, out float3 normal)
		{
			float3 x = math.abs(lp) - half;
			float3 float5 = math.max(x, 0f);
			float num = math.lengthsq(float5);
			if (num > 1E-16f)
			{
				point = math.clamp(lp, -half, half);
				normal = float5 * math.rsqrt(num) * math.sign(lp);
				return;
			}
			float3 float6;
			if (x.x > x.y)
			{
				float6 = ((x.x > x.z) ? new float3(1f, 0f, 0f) : new float3(0f, 0f, 1f));
			}
			else
			{
				float6 = ((x.y > x.z) ? new float3(0f, 1f, 0f) : new float3(0f, 0f, 1f));
			}
			normal = float6 * ((math.dot(lp, float6) >= 0f) ? 1f : (-1f));
			point = math.clamp(lp, -half, half) * (1f - float6) + normal * half;
		}

		internal static float PointBoxColliderDetection(ref float3 nextpos, float radius, in AABB aabb, in ColliderManager.WorkData cwork, out float3 normal)
		{
			normal = 0;
			if (!aabb.Overlaps(in cwork.aabb))
			{
				return float.MaxValue;
			}
			float3 c = cwork.oldPos.c0;
			float3 c2 = cwork.nextPos.c0;
			float3 c3 = cwork.oldPos.c1;
			ClosestFeature(math.mul(cwork.inverseOldRot, nextpos - c), in c3, out var point, out var normal2);
			float3 planeDir = math.mul(cwork.rot, normal2);
			float3 planePos = c2 + math.mul(cwork.rot, point) + planeDir * radius;
			normal = planeDir;
			return MathUtility.IntersectPointPlaneDist(in planePos, in planeDir, in nextpos, out nextpos);
		}

		internal static float EdgeBoxColliderDetection(ref float3x2 nextPosE, in float2 radiusE, in AABB aabbE, float cfr, in ColliderManager.WorkData cwork, out float3 normal)
		{
			normal = 0;
			if (!aabbE.Overlaps(in cwork.aabb))
			{
				return float.MaxValue;
			}
			float3 c = cwork.oldPos.c0;
			float3 c2 = cwork.nextPos.c0;
			float3 c3 = cwork.oldPos.c1;
			float3 float5 = math.mul(cwork.inverseOldRot, nextPosE.c0 - c);
			float3 float6 = math.mul(cwork.inverseOldRot, nextPosE.c1 - c) - float5;
			float num = math.length(float6) * 0.0001f;
			float num2 = 0f;
			float num3 = 1f;
			for (int i = 0; i < 6; i++)
			{
				float num4 = (num2 + num3) * 0.5f;
				ClosestFeature(float5 + float6 * num4, in c3, out var _, out var normal2);
				float num5 = math.dot(normal2, float6);
				if (num5 > num)
				{
					num3 = num4;
					continue;
				}
				if (num5 < 0f - num)
				{
					num2 = num4;
					continue;
				}
				num2 = num4;
				num3 = num4;
				break;
			}
			float num6 = (num2 + num3) * 0.5f;
			ClosestFeature(float5 + float6 * num6, in c3, out var point2, out var normal3);
			float3 float7 = math.mul(cwork.rot, normal3);
			float3 float8 = c2 + math.mul(cwork.rot, point2);
			normal = float7;
			float3 float9 = math.lerp(nextPosE.c0, nextPosE.c1, num6);
			float num7 = math.dot(float7, float9 - float8);
			float num8 = math.lerp(radiusE.x, radiusE.y, num6);
			if (!(num7 <= num8 + cfr))
			{
				return float.MaxValue;
			}
			if (num7 > num8)
			{
				return num7 - num8;
			}
			float num9 = num8 - num7;
			float2 float10 = new float2(1f - num6, num6);
			float3x2 float3x5 = new float3x2(float7 * float10.x, float7 * float10.y);
			float num10 = num9 / math.dot(float10, float10);
			float3x2 float3x6 = float3x5 * num10;
			nextPosE += float3x6;
			return 0f - num9;
		}
	}
}
