using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture;

public delegate void VTFinalizerCallback(int pageIndex, Texture[] tex, CommandBuffer cmd, int srcSize, int srcOffsetX, int srcOffsetY);
