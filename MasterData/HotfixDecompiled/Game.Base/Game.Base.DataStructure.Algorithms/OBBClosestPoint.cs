namespace Game.Base.DataStructure.Algorithms
{
	public class OBBClosestPoint
	{
		public enum BoxFace
		{
			Left,
			Right,
			Bottom,
			Top,
			Backward,
			Forward
		}

		public unsafe static TSVector ClosestPointOnSurface(TSVector unitPos, TSQuaternion unitRot, TSVector center, TSQuaternion colRot, TSVector size, TSVector worldP, out BoxFace face)
		{
			int num = 3;
			FP fP = default;
			FP fP7 = default;
			TSVector tSVector = default;
			TSVector tSVector10 = default;
			FP fP5 = default;
			TSVector tSVector8 = default;
			FP fP4 = default;
			TSVector tSVector7 = default;
			FP fP6 = default;
			TSVector tSVector9 = default;
			TSVector tSVector2 = default;
			TSVector tSVector5 = default;
			TSVector tSVector4 = default;
			FP fP2 = default;
			FP fP3 = default;
			TSVector tSVector3 = default;
			while (true)
			{
				TSVector tSVector6;
				switch (num)
				{
				case 0:
					fP = fP7;
					tSVector = tSVector10;
					face = (BoxFace)5;
					goto IL_00ba;
				case 11:
					fP = fP5;
					tSVector = tSVector8;
					face = (BoxFace)(0);
					goto IL_03a0;
				case 6:
					fP = fP4;
					tSVector = tSVector7;
					face = (BoxFace)(4);
					goto IL_00ae;
				case 5:
					fP = fP6;
					tSVector = tSVector9;
					face = (BoxFace)2;
					goto IL_01f5;
				case 8:
					tSVector2 = new TSVector(tSVector5.x, TSMath.Clamp((tSVector4.y), (-(tSVector5.y)), (tSVector5.y)), TSMath.Clamp((tSVector4.z), (-(tSVector5.z)), (tSVector5.z)));
					tSVector6 = (tSVector4) - (tSVector2);
					fP2 = ((TSVector*)((nint)(&tSVector6)))->sqrMagnitude;
					if ((fP2) < (fP))
					{
						num = 10;
						break;
					}
					goto IL_015c;
				case 4:
					tSVector10 = new TSVector(TSMath.Clamp((tSVector4.x), (-(tSVector5.x)), (tSVector5.x)), TSMath.Clamp((tSVector4.y), (-(tSVector5.y)), (tSVector5.y)), tSVector5.z);
					tSVector6 = (tSVector4) - (tSVector10);
					fP7 = ((TSVector*)((nint)(&tSVector6)))->sqrMagnitude;
					if ((fP7) < (fP))
					{
						num = 0;
						break;
					}
					goto IL_00ba;
				case 7:
					tSVector9 = new TSVector(TSMath.Clamp((tSVector4.x), (-(tSVector5.x)), (tSVector5.x)), -(tSVector5.y), TSMath.Clamp((tSVector4.z), (-(tSVector5.z)), (tSVector5.z)));
					tSVector6 = (tSVector4) - (tSVector9);
					fP6 = ((TSVector*)((nint)(&tSVector6)))->sqrMagnitude;
					if ((fP6) < (fP))
					{
						num = 5;
						break;
					}
					goto IL_01f5;
				default:
					tSVector4 = OBBClosestPoint.WorldToLocal((unitPos), (unitRot), (center), (colRot), (worldP));
					tSVector5 = (size) * ((FP)(1671585825));
					fP = FP.MaxValue;
					tSVector = TSVector.zero;
					face = (BoxFace)(0);
					tSVector8 = new TSVector(-(tSVector5.x), TSMath.Clamp((tSVector4.y), (-(tSVector5.y)), (tSVector5.y)), TSMath.Clamp((tSVector4.z), (-(tSVector5.z)), (tSVector5.z)));
					tSVector6 = (tSVector4) - (tSVector8);
					fP5 = ((TSVector*)((nint)(&tSVector6)))->sqrMagnitude;
					if ((fP5) < (fP))
					{
						num = 11;
						break;
					}
					goto IL_03a0;
				case 12:
					tSVector7 = new TSVector(TSMath.Clamp((tSVector4.x), (-(tSVector5.x)), (tSVector5.x)), TSMath.Clamp((tSVector4.y), (-(tSVector5.y)), (tSVector5.y)), -(tSVector5.z));
					tSVector6 = (tSVector4) - (tSVector7);
					fP4 = ((TSVector*)((nint)(&tSVector6)))->sqrMagnitude;
					if ((fP4) < (fP))
					{
						num = 6;
						break;
					}
					goto IL_00ae;
				case 2:
					fP = fP3;
					tSVector = tSVector3;
					face = (BoxFace)3;
					goto IL_0295;
				case 1:
					tSVector3 = new TSVector(TSMath.Clamp((tSVector4.x), (-(tSVector5.x)), (tSVector5.x)), tSVector5.y, TSMath.Clamp((tSVector4.z), (-(tSVector5.z)), (tSVector5.z)));
					tSVector6 = (tSVector4) - (tSVector3);
					fP3 = ((TSVector*)((nint)(&tSVector6)))->sqrMagnitude;
					if ((fP3) < (fP))
					{
						num = 2;
						break;
					}
					goto IL_0295;
				case 10:
					fP = fP2;
					tSVector = tSVector2;
					face = (BoxFace)(1);
					goto IL_015c;
				case 9:
					{
						return OBBClosestPoint.LocalToWorld((unitPos), (unitRot), (center), (colRot), (tSVector));
					}
					IL_0295:
					num = 12;
					break;
					IL_00ae:
					num = 4;
					break;
					IL_03a0:
					num = 8;
					break;
					IL_00ba:
					num = 9;
					break;
					IL_015c:
					num = 7;
					break;
					IL_01f5:
					num = 1;
					break;
				}
			}
		}

		private static TSVector WorldToLocal(TSVector unitPos, TSQuaternion unitRot, TSVector center, TSQuaternion colRot, TSVector worldP)
		{
			TSVector tSVector = (worldP) - (unitPos);
			tSVector = (TSQuaternion.Inverse((unitRot))) * (tSVector);
			tSVector = (tSVector) - (center);
			return (TSQuaternion.Inverse((colRot))) * (tSVector);
		}

		private static TSVector LocalToWorld(TSVector unitPos, TSQuaternion unitRot, TSVector center, TSQuaternion colRot, TSVector localP)
		{
			TSVector tSVector = ((colRot) * (localP)) + (center);
			return ((unitRot) * (tSVector)) + (unitPos);
		}
	}
}
