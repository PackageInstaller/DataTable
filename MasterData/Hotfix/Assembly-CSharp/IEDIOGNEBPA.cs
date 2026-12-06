using UnityEngine;

public static class IEDIOGNEBPA
{
	private static Collider2D[] OKJJHBLJING = new Collider2D[8];

	private const float DHMJLBDFJJA = 1E-06f;

	public static bool KFNAOCIEPHL(Rigidbody2D NNMMEPDOHAB, Vector2 KNDIDKCCPCJ, float NPAPLLPKBHN, ContactFilter2D IEHEBKAMMLC, out Vector2 OIAODKAJCGJ)
	{
		int num = Physics2D.OverlapBox(NNMMEPDOHAB.position, KNDIDKCCPCJ, NNMMEPDOHAB.rotation, IEHEBKAMMLC, OKJJHBLJING);
		OIAODKAJCGJ = Vector2.zero;
		Vector2 vector = KNDIDKCCPCJ * 0.5f;
		bool result = false;
		for (int i = 0; i < num; i++)
		{
			Collider2D collider2D = OKJJHBLJING[i];
			if (collider2D.gameObject == NNMMEPDOHAB.gameObject)
			{
				continue;
			}
			Vector2 vector2 = collider2D.bounds.center;
			Vector2 vector3 = collider2D.bounds.extents;
			Vector2 vector4 = NNMMEPDOHAB.position - vector2;
			float num2 = vector.x + vector3.x - Mathf.Abs(vector4.x) + NPAPLLPKBHN;
			float num3 = vector.y + vector3.y - Mathf.Abs(vector4.y) + NPAPLLPKBHN;
			if (!(num2 <= 0f) && !(num3 <= 0f))
			{
				if (num2 < num3)
				{
					OIAODKAJCGJ.x += Mathf.Sign(vector4.x) * num2;
				}
				else
				{
					OIAODKAJCGJ.y += Mathf.Sign(vector4.y) * num3;
				}
				result = true;
			}
		}
		return result;
	}

	public static bool MFFMIEOCOIA(Vector3 NECKPKCEBJM)
	{
		return NECKPKCEBJM.sqrMagnitude < 1E-06f;
	}
}
