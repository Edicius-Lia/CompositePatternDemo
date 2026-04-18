using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompositePatternDemo
{
    /// <summary>
    /// 抽象组件：文件和文件夹的统一父类
    /// </summary>
    public abstract class FileSystemItem(string name)
    {
        public string Name { get; set; } = name;

        // 统一方法：展示结构（缩进显示层级）
        public abstract void Display(int depth = 0);

        // 统一方法：计算大小
        public abstract long GetSize();
    }
}
