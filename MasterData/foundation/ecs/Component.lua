local Component = System.NewClass("Component", IDestroyable)

function Component:ctor()
end

function Component:GetComponent(T)
  return self.parent:GetComponent1(T)
end

function Component:GetComponent1(T)
  return self.parent:GetComponent1(T)
end

function Component:GetOrAddComponent(T, ...)
  return self.parent:GetOrAddComponent(T, ...)
end

function Component:AddComponent(T, ...)
  return self.parent:AddComponent(T, ...)
end

function Component:Destroy()
  self.parent:DestroyComponent(self)
end

function Component:Awake()
end

function Component:Update()
end

function Component:Start()
end

function Component:OnDestroy()
end

function Component:isDestroyed()
  return self.destroyed
end

return Component
