namespace VGame.Battle.Function
{
	public static class OBBCollision
	{
		public unsafe static bool GetSeparatingPlane(TSVector RPos, TSVector Plane, OBB box1, OBB box2)
		{
			return (TSMath.Abs((TSVector.Dot((RPos), (Plane))))) > ((((((TSMath.Abs((TSVector.Dot(((((OBB*)((nint)(&box1)))->XAxis) * (((OBB*)((nint)(&box1)))->Half_size.x)), (Plane))))) + (TSMath.Abs((TSVector.Dot(((((OBB*)((nint)(&box1)))->YAxis) * (((OBB*)((nint)(&box1)))->Half_size.y)), (Plane)))))) + (TSMath.Abs((TSVector.Dot(((((OBB*)((nint)(&box1)))->ZAxis) * (((OBB*)((nint)(&box1)))->Half_size.z)), (Plane)))))) + (TSMath.Abs((TSVector.Dot(((((OBB*)((nint)(&box2)))->XAxis) * (((OBB*)((nint)(&box2)))->Half_size.x)), (Plane)))))) + (TSMath.Abs((TSVector.Dot(((((OBB*)((nint)(&box2)))->YAxis) * (((OBB*)((nint)(&box2)))->Half_size.y)), (Plane)))))) + (TSMath.Abs((TSVector.Dot(((((OBB*)((nint)(&box2)))->ZAxis) * (((OBB*)((nint)(&box2)))->Half_size.z)), (Plane))))));
		}

		public unsafe static bool Intersects(this OBB box1, OBB box2)
		{
			TSVector tSVector = default;
						goto __obf_state_8_default;
			__obf_state_8_11:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (TSVector.Cross((((OBB*)((nint)(&box1)))->XAxis), (((OBB*)((nint)(&box2)))->XAxis))), (box1), (box2)))
				{
					goto __obf_state_8_1;
				}
				goto IL_03ca;
			__obf_state_8_8:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (TSVector.Cross((((OBB*)((nint)(&box1)))->ZAxis), (((OBB*)((nint)(&box2)))->XAxis))), (box1), (box2)))
				{
					goto __obf_state_8_15;
				}
				goto IL_03ca;
			__obf_state_8_10:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (TSVector.Cross((((OBB*)((nint)(&box1)))->YAxis), (((OBB*)((nint)(&box2)))->XAxis))), (box1), (box2)))
				{
					goto __obf_state_8_14;
				}
				goto IL_03ca;
			__obf_state_8_15:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (TSVector.Cross((((OBB*)((nint)(&box1)))->ZAxis), (((OBB*)((nint)(&box2)))->YAxis))), (box1), (box2)))
				{
					goto __obf_state_8_7;
				}
				goto IL_03ca;
			__obf_state_8_2:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (((OBB*)((nint)(&box2)))->YAxis), (box1), (box2)))
				{
					goto __obf_state_8_5;
				}
				goto IL_03ca;
			__obf_state_8_default:
				tSVector = (box2.pos) - (box1.pos);
				if (!OBBCollision.GetSeparatingPlane((tSVector), (((OBB*)((nint)(&box1)))->XAxis), (box1), (box2)))
				{
					goto __obf_state_8_3;
				}
				goto IL_03ca;
			__obf_state_8_12:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (TSVector.Cross((((OBB*)((nint)(&box1)))->XAxis), (((OBB*)((nint)(&box2)))->ZAxis))), (box1), (box2)))
				{
					goto __obf_state_8_10;
				}
				goto IL_03ca;
			__obf_state_8_1:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (TSVector.Cross((((OBB*)((nint)(&box1)))->XAxis), (((OBB*)((nint)(&box2)))->YAxis))), (box1), (box2)))
				{
					goto __obf_state_8_12;
				}
				goto IL_03ca;
			__obf_state_8_3:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (((OBB*)((nint)(&box1)))->YAxis), (box1), (box2)))
				{
					goto __obf_state_8_13;
				}
				goto IL_03ca;
			__obf_state_8_7:
				return (OBBCollision.GetSeparatingPlane((tSVector), (TSVector.Cross((((OBB*)((nint)(&box1)))->ZAxis), (((OBB*)((nint)(&box2)))->ZAxis))), (box1), (box2)) ? 1 : 0) == 0;
			__obf_state_8_13:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (((OBB*)((nint)(&box1)))->ZAxis), (box1), (box2)))
				{
					goto __obf_state_8_4;
				}
				goto IL_03ca;
			__obf_state_8_0:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (TSVector.Cross((((OBB*)((nint)(&box1)))->YAxis), (((OBB*)((nint)(&box2)))->ZAxis))), (box1), (box2)))
				{
					goto __obf_state_8_8;
				}
				goto IL_03ca;
			__obf_state_8_14:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (TSVector.Cross((((OBB*)((nint)(&box1)))->YAxis), (((OBB*)((nint)(&box2)))->YAxis))), (box1), (box2)))
				{
					goto __obf_state_8_0;
				}
				goto IL_03ca;
			__obf_state_8_4:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (((OBB*)((nint)(&box2)))->XAxis), (box1), (box2)))
				{
					goto __obf_state_8_2;
				}
				goto IL_03ca;
			__obf_state_8_5:
				if (!OBBCollision.GetSeparatingPlane((tSVector), (((OBB*)((nint)(&box2)))->ZAxis), (box1), (box2)))
				{
					goto __obf_state_8_11;
				}
				goto IL_03ca;
			__obf_state_8_6:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_03ca:
				goto __obf_state_8_6;


		}
	}
}
