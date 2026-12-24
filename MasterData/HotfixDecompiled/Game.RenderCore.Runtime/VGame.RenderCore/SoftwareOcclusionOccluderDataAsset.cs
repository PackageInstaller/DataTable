namespace VGame.RenderCore
{
	[CreateAssetMenu(fileName = "SoftwareOcclusionOccluderData", menuName = "Rendering/Software Occlusion/Occluder Data")]
	public sealed class SoftwareOcclusionOccluderDataAsset : ScriptableObject
	{
		public const int CurrentVersion = 2;

		[SerializeField]
		private int _version = 2;

		[SerializeField]
		[HideInInspector]
		private int _contentRevision;

		[SerializeField]
		private Vector3[] _vertices = Array.Empty<Vector3>();

		[SerializeField]
		private int[] _indices = Array.Empty<int>();

		[SerializeField]
		private SoftwareOcclusionOccluderRecord[] _occluders = Array.Empty<SoftwareOcclusionOccluderRecord>();

		[SerializeField]
		private Bounds _localBounds;

		public int Version => _version;

		public int ContentRevision => _contentRevision;

		public Vector3[] Vertices => _vertices;

		public int[] Indices => _indices;

		public SoftwareOcclusionOccluderRecord[] Occluders => _occluders;

		public Bounds LocalBounds => _localBounds;

		public int TriangleCount => ExprUtility.Divide((_indices.Length), (3));

		public bool IsValid => ((SoftwareOcclusionOccluderDataAsset)(this)).Validate();

		private bool Validate()
		{
			int num = 1;
			int num3 = default;
			SoftwareOcclusionOccluderRecord softwareOcclusionOccluderRecord = default;
			int num4 = default;
			int num6 = default;
			int num2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0344;
				case 8:
					if (softwareOcclusionOccluderRecord.IndexOffset >= 0)
					{
						num = 6;
						break;
					}
					goto IL_0363;
				case 6:
					if (softwareOcclusionOccluderRecord.IndexCount >= 3)
					{
						num = 15;
						break;
					}
					goto IL_0363;
				case 14:
					if (_vertices.Length != 0)
					{
						num = 5;
						break;
					}
					goto IL_01d3;
				default:
					if (_version == 2)
					{
						num = 14;
						break;
					}
					goto IL_01d3;
				case 11:
					if (_occluders.Length != 0)
					{
						num = 12;
						break;
					}
					goto IL_01d3;
				case 17:
					softwareOcclusionOccluderRecord = _occluders[num4];
					if (softwareOcclusionOccluderRecord.VertexOffset >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					goto IL_0363;
				case 0:
					if (softwareOcclusionOccluderRecord.VertexCount > 0)
					{
						num = 20;
						break;
					}
					goto IL_0363;
				case 9:
					num = ((num4 < _occluders.Length) ? 17 : 19);
					break;
				case 18:
					num = ((num3 < num6) ? 10 : 13);
					break;
				case 4:
					if (num2 >= num5)
					{
						goto IL_01bb;
					}
					num = 3;
					break;
				case 16:
					return (byte)(0) != 0;
				case 20:
					if (softwareOcclusionOccluderRecord.VertexOffset <= _vertices.Length - softwareOcclusionOccluderRecord.VertexCount)
					{
						num = 8;
						break;
					}
					goto IL_0363;
				case 21:
					num5 = softwareOcclusionOccluderRecord.VertexOffset + softwareOcclusionOccluderRecord.VertexCount;
					num6 = ExprUtility.Add((softwareOcclusionOccluderRecord.IndexOffset), (softwareOcclusionOccluderRecord.IndexCount));
					num3 = softwareOcclusionOccluderRecord.IndexOffset;
					goto IL_0344;
				case 7:
					if (softwareOcclusionOccluderRecord.IndexOffset <= ExprUtility.Subtract((_indices.Length), (softwareOcclusionOccluderRecord.IndexCount)))
					{
						num = 21;
						break;
					}
					goto IL_0363;
				case 12:
					num4 = 0;
					goto IL_01af;
				case 2:
					return (byte)(0) != 0;
				case 5:
					if (_indices.Length >= 3)
					{
						num = 11;
						break;
					}
					goto IL_01d3;
				case 15:
					if (ExprUtility.Rem((softwareOcclusionOccluderRecord.IndexCount), (3)) == 0)
					{
						num = 7;
						break;
					}
					goto IL_0363;
				case 13:
					num4 += 1;
					goto IL_01af;
				case 10:
					num2 = _indices[num3];
					if (num2 >= softwareOcclusionOccluderRecord.VertexOffset)
					{
						num = 4;
						break;
					}
					goto IL_01bb;
				case 19:
					{
						return (byte)(1) != 0;
					}
					IL_01af:
					num = 9;
					break;
					IL_01bb:
					num = 16;
					break;
					IL_0363:
					num = 22;
					break;
					IL_01d3:
					num = 2;
					break;
					IL_0344:
					num = 18;
					break;
				}
			}
		}
	}
}
