// See https://aka.ms/new-console-template for more information
using CompositePatternDemo;
using System.Xml.Linq;

Console.WriteLine("Hello, World!");

#region FileTest
// 1. 创建文件（叶子）
var file1 = new File("笔记.txt", 10);
var file2 = new File("图片.jpg", 1024);
var file3 = new File("视频.mp4", 10240);

// 2. 创建文件夹（组合）
var rootFolder = new Folder("根目录");
var mediaFolder = new Folder("媒体文件");

// 3. 组装树形结构
mediaFolder.Add(file2);
mediaFolder.Add(file3);

rootFolder.Add(file1);
rootFolder.Add(mediaFolder);

// 4. 统一调用：展示结构（不用区分文件/文件夹）
Console.WriteLine("=== 目录结构 ===");
rootFolder.Display();

// 5. 统一调用：计算总大小（不用区分文件/文件夹）
Console.WriteLine($"\n总大小：{rootFolder.GetSize()}KB");
#endregion

#region GoodsTest

// 调用
var phone = new SingleGoods { Name = "手机", Price = 5999 };
var earphone = new SingleGoods { Name = "耳机", Price = 399 };
var package = new GoodsPackage { Name = "手机套餐" };
package.Add(phone);
package.Add(earphone);
package.ShowInfo();
Console.WriteLine($"套餐总价(套餐九折)：{package.GetPrice()}元");
#endregion

#region OrganizationTest

var hr = new Department("人事部");
var it = new Department("IT部");
var emp1 = new Employee("Alice");
var emp2 = new Employee("Bob");
hr.Add(emp1);
it.Add(emp2);
var company = new Department("公司");
company.Add(hr);
company.Add(it);
company.Display();

#endregion

Console.ReadLine();


#region FileSystem
/// <summary>
/// 叶子节点：文件，没有子节点
/// </summary>
public class File(string name, long size) : FileSystemItem(name)
{
    public long Size { get; set; } = size;

    // 展示自身
    public override void Display(int depth = 0)
    {
        Console.WriteLine($"{new string('-', depth)} 文件：{Name}（{Size}KB）");
    }

    // 返回自身大小
    public override long GetSize()
    {
        return Size;
    }
}

/// <summary>
/// 组合节点：文件夹，包含文件/子文件夹
/// </summary>
public class Folder : FileSystemItem
{
    // 子节点集合
    private List<FileSystemItem> _children = [];

    public Folder(string name) : base(name) { }

    // 添加子节点
    public void Add(FileSystemItem item)
    {
        _children.Add(item);
    }

    // 删除子节点
    public void Remove(FileSystemItem item)
    {
        _children.Remove(item);
    }

    // 展示自身 + 所有子节点
    public override void Display(int depth = 0)
    {
        Console.WriteLine($"{new string('-', depth)} 文件夹：{Name}");

        // 递归展示子节点
        foreach (var item in _children)
        {
            item.Display(depth + 2);
        }
    }

    // 递归计算所有子节点总大小
    public override long GetSize()
    {
        long total = 0;
        foreach (var item in _children)
        {
            total += item.GetSize();
        }
        return total;
    }
}
#endregion

#region GoodsSystem
// 抽象组件
public abstract class Goods
{
    public string Name { get; set; }
    public abstract decimal GetPrice();
    public abstract void ShowInfo();
}

// 叶子：单个商品
public class SingleGoods : Goods
{
    public decimal Price { get; set; }
    public override decimal GetPrice() => Price;
    public override void ShowInfo() => Console.WriteLine($"商品：{Name}，价格：{Price}元");
}

// 组合：商品套餐
public class GoodsPackage : Goods
{
    private List<Goods> _goods = new List<Goods>();
    public void Add(Goods goods) => _goods.Add(goods);
    public override decimal GetPrice() => _goods.Sum(g => g.GetPrice() * (decimal)0.9);
    public override void ShowInfo()
    {
        Console.WriteLine($"套餐：{Name}，包含：");
        foreach (var g in _goods) g.ShowInfo();
    }
}

#endregion

#region OrganizationSystem
public interface IOrganizationComponent
{
    string Name { get; }

    void Display(int depth = 0);

    int GetEmployeeCount();
}

public class Employee(string name) : IOrganizationComponent
{
    public string Name { get; private set; } = name;

    public void Display(int depth = 0) => Console.WriteLine($"{new string('-', depth)} 员工：{Name}");
    public int GetEmployeeCount() => 1;
}

public class Department(string name) : IOrganizationComponent
{
    public string Name { get; private set; } = name;
    private List<IOrganizationComponent> _components = [];
    public void Add(IOrganizationComponent component) => _components.Add(component);
    public void Remove(IOrganizationComponent component) => _components.Remove(component);
    public void Display(int depth = 0)
    {
        Console.WriteLine($"{new string('-', depth)} 部门：{Name}");
        foreach (var comp in _components) comp.Display(depth + 2);
    }
    public int GetEmployeeCount() => _components.Sum(c => c.GetEmployeeCount());
}
#endregion