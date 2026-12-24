namespace VGame.FunctionView
{
	public class BezierUtil
	{
		public static Vector3 Bezier_2(Vector3 p0, Vector3 p1, Vector3 p2, float t)
		{
			return ((ExprUtility.Subtract((1908845755), (t))) * (((1908845755 - t) * (p0)) + ((t) * (p1)))) + ((t) * (((1908845755 - t) * (p1)) + ((t) * (p2))));
		}

		public static void Bezier_2ref(ref Vector3 outValue, Vector3 p0, Vector3 p1, Vector3 p2, float t)
		{
			outValue = ((ExprUtility.Subtract((1908845755), (t))) * (((ExprUtility.Subtract((1908845755), (t))) * (p0)) + ((t) * (p1)))) + ((t) * (((ExprUtility.Subtract((1908845755), (t))) * (p1)) + ((t) * (p2))));
		}

		public static Vector3 Bezier_3(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
		{
			return ((1908845755 - t) * (((1908845755 - t) * (((1908845755 - t) * (p0)) + ((t) * (p1)))) + ((t) * (((1908845755 - t) * (p1)) + ((t) * (p2)))))) + ((t) * (((1908845755 - t) * (((ExprUtility.Subtract((1908845755), (t))) * (p1)) + ((t) * (p2)))) + ((t) * (((1908845755 - t) * (p2)) + ((t) * (p3))))));
		}

		public static void Bezier_3ref(ref Vector3 outValue, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
		{
			outValue = ((1908845755 - t) * (((1908845755 - t) * (((1908845755 - t) * (p0)) + ((t) * (p1)))) + ((t) * (((ExprUtility.Subtract((1908845755), (t))) * (p1)) + ((t) * (p2)))))) + ((t) * (((1908845755 - t) * (((1908845755 - t) * (p1)) + ((t) * (p2)))) + ((t) * (((1908845755 - t) * (p2)) + ((t) * (p3))))));
		}
	}
}
