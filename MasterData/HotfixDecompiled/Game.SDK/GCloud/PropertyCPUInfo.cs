namespace GCloud
{
	public class PropertyCPUInfo : GCloudPropertyInfo
	{
		public string Module;

		public uint CPUAffinity;

		public PropertyCPUInfo()
			: base(1u)
		{
			CPUAffinity = 0u;
		}

		public PropertyCPUInfo(string module, uint cpu)
			: base(1u)
		{
			Module = module;
			CPUAffinity = cpu;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			base.WriteTo(writer);
			writer.Write(Module);
			writer.Write(CPUAffinity);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			base.ReadFrom(reader);
			reader.Read(ref Module);
			reader.Read(ref CPUAffinity);
		}
	}
}
