//new commit
#include <iostream>
#include <vector>
#include <cstdlib>
#include <ctime>

void mySwap(int& a, int& b)
{
    int temp = a;
    a = b;
    b = temp;
}

void selectionSortMax(std::vector<int>& arr)
{
    int n = arr.size();
    for (int i = 0; i < n - 1; ++i)
    {
        int maxIndex = i;
        for (int j = i + 1; j < n; ++j)
        {
            if (arr[j] < arr[maxIndex])
            {
                maxIndex = j;
            }
        }
        if (maxIndex != i)
        {
            mySwap(arr[i], arr[maxIndex]);
        }
    }
}

void printArray(const std::vector<int>& arr)
{
    for (int value : arr) {
        std::cout << value << " ";
    }
    std::cout << std::endl;
}

int main()
{
    // Инициализация генератора случайных чисел
    std::srand(std::time(nullptr));

    int size = 25; //размер массива
    std::vector<int> array(size);
    for (int i = 0; i < size; ++i)
    {
        array[i] = std::rand() % 100; // случайные числа от 0 до 99
    }

    std::cout << "Исходный массив:" << std::endl;
    printArray(array);

    selectionSortMax(array);

    std::cout << "Массив после сортировки простым выбором:" << std::endl;
    printArray(array);

    return 0;
}

